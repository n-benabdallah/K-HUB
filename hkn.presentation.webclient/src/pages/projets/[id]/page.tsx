import { useParams } from "react-router-dom";
import useSWR from 'swr';
import { IProjetDTO } from "../../../models/IProjetDTO";
import SimpleLoader from "../../../components/loaders/SimpleLoader";
import NotesList from "../../../components/notes/lists/NotesList";
import { INoteDTO } from "../../../models/INoteDTO";
import AddNoteToProjetForm from "../../../components/notes/forms/AddNoteToProjetForm";
import { invoke, useSignalREffect } from "../../../contexts/ProjetSignalRContext";
import React from "react";
import { IUserDTO } from "../../../models/IUserDTO";
import { AuthenticationContext } from "../../../contexts/AuthenticationContext";

export default function ProjetPage() {
  const { email } = React.useContext(AuthenticationContext);
  const {projetId} = useParams();
  const [users, setUsers] = React.useState<IUserDTO[]>([]);
  const [lockUser, setLockUser] = React.useState<IUserDTO | undefined>(undefined);
  const [isPageLocked, setIsPageLocked] = React.useState<boolean>(true);

  const { data: dataProjet, error: errorProjet } = useSWR<IProjetDTO>(`/projets/${projetId}`);
  const { data: dataNotes, error: errorNotes } = useSWR<INoteDTO[]>(dataProjet ? `/projets/${projetId}/notes` : null);

  React.useEffect(() => {
    if(users.length > 0 && !lockUser) invoke('AskToLockProjet', projetId);
  }, [users])

  React.useEffect(() => {
    if (lockUser?.email == email) {
      setIsPageLocked(false);
    } else {
      setIsPageLocked(true);
    }
  }, [lockUser])

  React.useEffect(() => {
    invoke('OpeningProjet', projetId);
    return () => {
      invoke('UnlockProjet', projetId)
      invoke('LeavingProjet', projetId);
    }
  }, [])

  useSignalREffect("UsersOnProjet", (sent_users: IUserDTO[]) => {
    setUsers(sent_users)
  }, [users]);

  useSignalREffect("OpenedProjet", (user: IUserDTO) => {
    setUsers([...users, user])
  }, [users]);

  useSignalREffect("ClosedProjet", (id: string) => {
    console.log("closed project", id)
    const newUsers = users.filter(user => user.id !== id);
    setUsers([...newUsers]);
  }, [users]);

  useSignalREffect("UserLockedProjet", (user: IUserDTO) => {
    setLockUser(user);
  }, [lockUser]);

  useSignalREffect("UserUnlockedProjet", (user: IUserDTO) => {
    setLockUser(undefined);
  }, [lockUser]);

  if(!dataProjet && !errorProjet) {
    return (
      <SimpleLoader />
    )
  }
  return (
    <>
      <div className='flex flex-col gap-4 items-center'>
        <h1 className='text-3xl uppercase font-bold text-center'>{dataProjet!.nom}</h1>
        <caption>{new Date(dataProjet!.createdAt).toLocaleDateString('fr')}</caption>
        <div className="flex mb-5 -space-x-4">
          {users.map(user => {
            return (
              <div key={user.id} data-tooltip-target="tooltip-default" className="flex items-center justify-center w-10 h-10 text-xs font-medium text-white bg-gray-700 border-2 border-white rounded-full hover:bg-gray-600 dark:border-gray-800">
                {user.prenom.slice(0, 1)}
                {user.nom.slice(0, 1)}
              </div>
            )
          })}
        </div>
        {lockUser ? 
          <div className="relative inline-flex items-center justify-center w-10 h-10 overflow-hidden bg-gray-100 rounded-full dark:bg-gray-600">
            <span className="font-medium text-gray-600 dark:text-gray-300">{lockUser.prenom.slice(0,1)}{lockUser.nom.slice(0,1)}</span>
            <span className="top-0 left-7 absolute z-10 w-3.5 h-3.5 bg-green-400 border-2 border-white dark:border-gray-800 rounded-full"></span>
          </div> : null}
        <div className='max-w-xl w-full'>
          <AddNoteToProjetForm projetId={dataProjet!.id} disabled={isPageLocked} />
        </div>
        {dataNotes ? 
          <NotesList notes={dataNotes} />
        : null}
      </div>
    </>
  )
}
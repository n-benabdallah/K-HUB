import { DndProvider } from "react-dnd";
import Board from "../../../components/kanban/Board";
import Column from "../../../components/kanban/Column";
import TacheOverview from "../../../components/taches/TacheOverview";
import { ITacheDTO } from "../../../models/ITacheDTO";
import { HTML5Backend } from "react-dnd-html5-backend";
import useSWR from "swr";
import { AccessLevelEnum } from "../../../models/AccessLevelEnum";
import Element from "../../../components/kanban/Element";
import { IUserDTO } from "../../../models/IUserDTO";
import axios from "axios";
import { API_URL } from "../../../environment";

interface DropResult {
  element: unknown;
  id?: string;
}

export default function Page() {
  const { data: dataUsers, error: errorUsers } = useSWR<IUserDTO[]>(`/users`);
  const { data: dataTaches, error: errortaches, mutate } = useSWR<ITacheDTO[]>(`/taches`);

  async function onAffectationChange(result: unknown) {
    if(result) {
      const dropResult: DropResult = result as DropResult;
      const tache: ITacheDTO = dropResult.element as ITacheDTO;
      const userId: string = dropResult.id as string;
      await axios.put(`${API_URL}/api/users/${userId}/taches/affectee/${tache.id}`);
      mutate();
    }
  }

  return (
    <>
      <DndProvider backend={HTML5Backend}>
        <Board title='Affectations'>
          <div className='flex flex-row gap-2'>
            <Column acceptTypes={[
              AccessLevelEnum.Courtier.toLocaleString(),
              AccessLevelEnum.Interne.toLocaleString(),
              AccessLevelEnum.Manager.toLocaleString(),
            ]}>
              {dataTaches?.filter(x => x.affectationUtilisateurId === null)?.map(tache => {
                return (
                  <Element key={tache.id} element={tache} type={tache.accessLevel.toLocaleString()} onDropped={onAffectationChange}>
                    <div className='rounded-md border border-gray-400'>
                      <TacheOverview tache={tache} size='sm' />
                    </div>
                  </Element>
                )
              })}
            </Column>
            <div className='flex-1 grid grid-cols-3 gap-2'>
              {dataUsers?.map(user => {
                return (
                  <Column key={user.id} id={user.id} title={`${user.prenom} ${user.nom}`} acceptTypes={[AccessLevelEnum.Interne.toLocaleString()]}>
                    {dataTaches?.filter(x => x.affectationUtilisateurId === user.id)?.map(tache => {
                      return (
                        <Element element={tache} key={tache.id} type={tache.accessLevel.toLocaleString()} onDropped={onAffectationChange}>
                          <div className='rounded-md border border-gray-400'>
                            <TacheOverview tache={tache} size='sm' />
                          </div>
                        </Element>
                      )
                    })}
                  </Column>
                );
              })}
            </div>
          </div>
        </Board>
      </DndProvider>
    </>
  )
}
import { DndProvider } from "react-dnd"
import { HTML5Backend } from "react-dnd-html5-backend"
import Board from "../../kanban/Board"
import Column from "../../kanban/Column"
import { AccessLevelEnum } from "../../../models/AccessLevelEnum"
import { ITacheDTO } from "../../../models/ITacheDTO"
import Element from "../../kanban/Element"
import TacheOverview from "../TacheOverview"
import { API_URL } from "../../../environment"
import axios from "axios"
import { useTaches, useTachesDispatch } from "../../../contexts/TachesContext"
import { useUsers } from "../../../contexts/UsersContext"

interface IProps {
}

export default function TacheBoard(props: IProps) {
  const { taches } = useTaches();
  const dispatch = useTachesDispatch();
  const users = useUsers();

  function onDropped(id: string | undefined, item: unknown) {
    dispatch({type: 'change_affectation', tache: item as ITacheDTO, userId: id});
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
              {taches?.filter(x => x.affectationUtilisateurId === null)?.map(tache => {
                return (
                  <Element key={tache.id} element={tache} type={tache.accessLevel.toLocaleString()} onDropped={onDropped}>
                    <div className='rounded-md border border-gray-400'>
                      <TacheOverview tache={tache} size='sm' />
                    </div>
                  </Element>
                )
              })}
            </Column>
            <div className='flex-1 grid grid-cols-3 gap-2'>
              {users?.map(user => {
                return (
                  <Column key={user.id} id={user.id} title={`${user.prenom} ${user.nom}`} acceptTypes={[AccessLevelEnum.Interne.toLocaleString()]}>
                    {taches?.filter(x => x.affectationUtilisateurId === user.id)?.map(tache => {
                      return (
                        <Element element={tache} key={tache.id} type={tache.accessLevel.toLocaleString()} onDropped={onDropped}>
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
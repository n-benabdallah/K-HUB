import { DndProvider } from "react-dnd"
import { HTML5Backend } from "react-dnd-html5-backend"
import Board from "../../kanban/Board"
import Column from "../../kanban/Column"
import { ITacheDTO } from "../../../models/ITacheDTO"
import Element from "../../kanban/Element"
import TacheOverview from "../TacheOverview"
import { useTaches, useTachesDispatch } from "../../../contexts/TachesContext"
import { useMembres } from "../../../contexts/MembresTacheContext"
import { TacheType } from "../../../models/TacheType"
import { TacheVisibilite } from "../../../models/TacheVisibilite"

export default function TacheBoard() {
  const { taches } = useTaches();
  const dispatch = useTachesDispatch();
  const membres = useMembres();

  function onDropped(id: string | undefined, item: unknown) {
    dispatch({type: 'change_affectation', tache: item as ITacheDTO, userId: id});
  }

  return (
    <>
      <DndProvider backend={HTML5Backend}>
        <Board title='Affectations'>
          <div className='flex flex-row gap-2'>
            <Column acceptTypes={[
              TacheVisibilite.Manager.toLocaleString(),
              TacheVisibilite.Interne.toLocaleString(),
              TacheVisibilite.Courtier.toLocaleString()
            ]}>
              {taches?.filter(x => x.affectationMembreId === null)?.map(tache => {
                return (
                  <Element key={tache.id} element={tache} type={tache.type.toLocaleString()} onDropped={onDropped}>
                    <div className='rounded-md border border-gray-400'>
                      <TacheOverview tache={tache} size='sm' />
                    </div>
                  </Element>
                )
              })}
            </Column>
            <div className='flex-1 grid grid-cols-3 gap-2'>
              {membres?.map(membre => {
                return (
                  <Column key={membre.id} id={membre.id} title={`${membre.user.prenom} ${membre.user.nom}`} acceptTypes={[
                    TacheVisibilite.Manager.toLocaleString(),
                    TacheVisibilite.Interne.toLocaleString(),
                    TacheVisibilite.Courtier.toLocaleString()
                  ]}>
                    {taches?.filter(x => x.affectationMembreId === membre.id)?.map(tache => {
                      tache.affectationMembre.user = membre.user
                      return (
                        <Element element={tache} key={tache.id} type={tache.type.toLocaleString()} onDropped={onDropped}>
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
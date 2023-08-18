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

interface IProps {
  taches: ITacheDTO[];
  onDropped: (element: unknown) => void;
  children: React.ReactNode;
}

export default function TacheBoard(props: IProps) {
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
              {props.taches?.filter(x => x.affectationUtilisateurId === null)?.map(tache => {
                return (
                  <Element key={tache.id} element={tache} type={tache.accessLevel.toLocaleString()} onDropped={props.onDropped}>
                    <div className='rounded-md border border-gray-400'>
                      <TacheOverview tache={tache} size='sm' />
                    </div>
                  </Element>
                )
              })}
            </Column>
            <div className='flex-1 grid grid-cols-3 gap-2'>
              {props.children}
            </div>
          </div>
        </Board>
      </DndProvider>
    </>
  )
}
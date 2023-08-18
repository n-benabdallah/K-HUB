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
import TacheBoard from "../../../components/taches/kanban/TacheBoard";
import TacheModal from "../../../components/taches/modals/TacheModal";
import { SelectedTacheProvider } from "../../../contexts/SelectedTacheContext";

interface DnDResult {
  element: unknown;
  id?: string;
}

export default function Page() {
  const { data: dataUsers, error: errorUsers } = useSWR<IUserDTO[]>(`/users`);
  const { data: dataTaches, error: errorTaches, mutate } = useSWR<ITacheDTO[]>(`/taches`);

  async function onAffectationChange(result: unknown) {
    if(result) {
      const dropResult: DnDResult = result as DnDResult;
      const tache: ITacheDTO = dropResult.element as ITacheDTO;
      const userId: string = dropResult.id as string;
      await axios.put(`${API_URL}/api/taches/${tache.id}/affectee/${userId}`);
      mutate();
    }
  }

  if (errorTaches) {
    return errorTaches;
  }

  if (!dataTaches && !errorTaches) {
    return 'Loading ...';
  }

  return (
    <>
      <SelectedTacheProvider>
        <TacheBoard taches={dataTaches!} onDropped={onAffectationChange}>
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
        </TacheBoard>
        <TacheModal />
      </SelectedTacheProvider>
    </>
  )
}
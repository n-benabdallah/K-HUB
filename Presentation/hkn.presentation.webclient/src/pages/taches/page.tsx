import useSWR from 'swr';
import TacheModal from "../../components/taches/modals/TacheModal";
import TachesTable from "../../components/taches/tables/TachesTable";
import { Link, useNavigate } from "react-router-dom";
import { ITacheDTO } from "../../models/ITacheDTO";
import { DndProvider } from 'react-dnd'
import { HTML5Backend } from 'react-dnd-html5-backend'
import Button from "../../controls/buttons/Button";
import { SelectedTacheProvider } from '../../contexts/SelectedTacheContext';

export default function Page() {
  const { data: dataTaches, error: errortaches } = useSWR<ITacheDTO[]>(`/taches`);
  const navigate = useNavigate();

  if (!dataTaches && !errortaches) {
    return (
      <>
        <p>Loading ...</p>
      </>
    )
  }

  return (
    <>
      <SelectedTacheProvider>
        <DndProvider backend={HTML5Backend}>
          <Button intent='critical' fullwidth onClick={() => navigate('/taches/affectation')}>Affectation des tâches</Button>
          <Button fullwidth onClick={() => navigate('/taches/cree')}>Creer une tâche</Button>
          <TachesTable taches={dataTaches!} />
        </DndProvider>
        <TacheModal />
      </SelectedTacheProvider>
    </>
  )
}
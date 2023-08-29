import useSWR from 'swr';
import TacheModal from "../../components/taches/modals/TacheModal";
import TachesTable from "../../components/taches/tables/TachesTable";
import { useNavigate } from "react-router-dom";
import { ITacheDTO } from "../../models/ITacheDTO";
import { DndProvider } from 'react-dnd'
import { HTML5Backend } from 'react-dnd-html5-backend'
import Button from "../../controls/buttons/Button";
import { TachesProvider } from '../../contexts/TachesContext';
import { MembresProvider } from '../../contexts/MembresTacheContext';
import { IMembreDTO } from '../../models/IMembreDTO';
import TacheWrapper from '../../components/taches/wrappers/TacheWrapper';

export default function Page() {
  const { data: dataTaches, error: errortaches } = useSWR<ITacheDTO[]>(`/taches`);
  const { data: dataMembres } = useSWR<IMembreDTO[]>(`/taches/membres`);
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
      <TachesProvider taches={dataTaches!}>
        <MembresProvider membres={dataMembres!}>
          <TacheWrapper>
            <DndProvider backend={HTML5Backend}>
              <Button intent='critical' fullwidth onClick={() => navigate('/taches/affectation')}>Affectation des tâches</Button>
              <Button fullwidth onClick={() => navigate('/taches/cree')}>Creer une tâche</Button>
              <TachesTable taches={dataTaches!} />
            </DndProvider>
          </TacheWrapper>
          <TacheModal />
        </MembresProvider>
      </TachesProvider>
    </>
  )
}
import { useReducer } from "react";
import useSWR from 'swr';
import TacheModal from "../../components/taches/modals/TacheModal";
import TachesTable from "../../components/taches/tables/TachesTable";
import { selectTacheReducer } from "../../reducers/selectTacheReducer";

import { Link } from "react-router-dom";
import { ITacheDTO } from "../../models/ITacheDTO";
import TextInputable from "../../controls/inputs/TextInputable";

export default function Page() {
  const { data: dataTaches, error: errortaches } = useSWR<ITacheDTO[]>(`/taches`);
  const [ tache ] = useReducer(selectTacheReducer, undefined);

  if (!dataTaches && !errortaches) {
    return (
      <>
        <p>Loading ...</p>
      </>
    )
  }

  return (
    <>
      <Link to='/taches/cree'>Creer une tâche</Link>
      <TachesTable taches={dataTaches!} />
      <TacheModal isOpen={false} />
      <TextInputable text='test' />
    </>
  )
}
import { useReducer } from "react";
import TacheModal from "../../components/taches/modals/TacheModal";
import TachesTable from "../../components/taches/tables/TachesTable";
import { selectTacheReducer } from "../../reducers/selectTacheReducer";

import { ListTacheModalContext, ListTacheModalDispatcherContext } from '../../contexts/ListTacheModalContext';

export default function Page() {
  const [ tache ] = useReducer(selectTacheReducer, undefined);
  return (
    <>
      <TachesTable taches={[]} />
      <TacheModal isOpen={false} />
    </>
  )
}
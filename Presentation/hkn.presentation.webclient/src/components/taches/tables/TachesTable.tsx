import { useReducer } from "react";
import { ITacheDTO } from "../../../models/ITacheDTO"
import { selectTacheReducer } from "../../../reducers/selectTacheReducer";
import TacheRow from "./TacheRow";

import UserDrop from "../dnd/UserDrop";

interface IProps {
  taches: ITacheDTO[];
}

export default function TachesTable(props: IProps) {
  const [ tache, dispatch ] = useReducer(selectTacheReducer, undefined);

  return (
    <>
      <div className="relative overflow-x-auto rounded-lg border">
        <table className="w-full text-sm text-left text-gray-500">
          <thead className="text-xs text-gray-700 uppercase bg-gray-50">
            <tr>
              <th scope="col" className="px-6 py-3 w-8">
                Id
              </th>
              <th scope="col" className="px-6 py-3">
                Titre
              </th>
              <th scope="col" className="px-6 py-3">
                Description
              </th>
              <th scope="col" className="px-6 py-3">
                Type
              </th>
            </tr>
          </thead>
          <tbody>
            {props.taches.map(tache => {
              return (
                <TacheRow key={tache.id} tache={tache} />
              )
            })}
          </tbody>
        </table>
      </div>
      <UserDrop />
    </>
  )
}
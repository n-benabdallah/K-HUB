import { useReducer } from "react";
import { ITacheDTO } from "../../../models/ITacheDTO"
import { selectTacheReducer } from "../../../reducers/selectTacheReducer";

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
                <tr key={tache.id} className="bg-white border-b dark:bg-gray-800 dark:border-gray-700 hover:bg-gray-50 dark:hover:bg-gray-600">
                  <th scope="row" className="px-6 py-4 font-medium text-gray-900 whitespace-nowrap dark:text-white">
                    {tache.id}
                  </th>
                  <td className="px-6 py-4">
                    <button onClick={() => dispatch({type: 'selected', tache: tache})}>
                      {tache.titre}
                    </button>
                  </td>
                  <td className="px-6 py-4">
                    {tache.description}
                  </td>
                  <td className="px-6 py-4">
                    {tache.type}
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>
    </>
  )
}
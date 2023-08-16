import { ITacheDTO } from "../../../models/ITacheDTO"

interface IProps {
  taches: ITacheDTO[];
}

export default function TachesTable(props: IProps) {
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
                Type
              </th>
            </tr>
          </thead>
          <tbody>
            <tr className="bg-white border-b dark:bg-gray-800 dark:border-gray-700 hover:bg-gray-50 dark:hover:bg-gray-600">
              <th scope="row" className="px-6 py-4 font-medium text-gray-900 whitespace-nowrap dark:text-white">
                #1
              </th>
              <td className="px-6 py-4">
                My Task
              </td>
              <td className="px-6 py-4">
                Nouvelle affaire
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </>
  )
}
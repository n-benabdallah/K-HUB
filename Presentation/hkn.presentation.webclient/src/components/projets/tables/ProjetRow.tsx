import { Link } from "react-router-dom";
import { IProjetDTO } from "../../../models/IProjetDTO"

interface IProps {
  projet: IProjetDTO;
}

export default function ProjetRow(props: IProps) {
  return (
    <>
      <tr className="bg-white dark:bg-gray-800">
        <th scope="row" className="px-6 py-4 font-medium text-gray-900 whitespace-nowrap dark:text-white">
            {props.projet.nom}
        </th>
        <td className="px-6 py-4">
            <Link to={`/projets/${props.projet.id}`}>Consulter</Link>
        </td>
      </tr>
    </>
  )
}
import { IProjetDTO } from "../../../models/IProjetDTO"
import ProjetRow from "./ProjetRow";

interface IProps {
	projets: IProjetDTO[];
}

export default function ProjetsTable(props: IProps) {
	return (
		<>

			<div className="relative overflow-x-auto max-w-xl w-full">
				<table className="w-full text-sm text-left text-gray-500 dark:text-gray-400">
					<thead className="text-xs text-gray-700 uppercase bg-gray-100 dark:bg-gray-700 dark:text-gray-400">
						<tr>
							<th scope="col" className="px-6 py-3 rounded-l-lg">
								Nom
							</th>
							<th scope="col" className="px-6 py-3 rounded-r-lg">
								Actions
							</th>
						</tr>
					</thead>
					<tbody>
						{props.projets?.map(projet => {
							return (
								<ProjetRow key={projet.id} projet={projet} />
							)
						})}
					</tbody>
				</table>
			</div>

		</>
	)
}
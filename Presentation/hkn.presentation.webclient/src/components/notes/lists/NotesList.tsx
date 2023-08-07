import { INoteDTO } from "../../../models/INoteDTO"

interface IProps {
  notes: INoteDTO[];
}

export default function NotesList(props: IProps) {
  return (
    <>
      <dl className="max-w-xl w-full text-gray-900 divide-y divide-gray-200 dark:text-white dark:divide-gray-700">
        {props.notes.map(note => {
          return (
            <div key={note.id} className="flex flex-col pb-3">
              <dt className="mb-1 text-gray-500 md:text-lg dark:text-gray-400">{`${note.createdBy?.prenom} ${note.createdBy?.nom} (${new Date(note.createdAt).toLocaleDateString('fr')})`}</dt>
              <dd className="text-lg font-semibold">{note.text}</dd>
            </div>
          )
        })}
      </dl>
    </>
  )
}
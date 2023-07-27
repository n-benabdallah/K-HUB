import { INoteDTO } from "../../../models/INoteDTO"

interface IProps {
  notes: INoteDTO[];
}

export default function NotesList(props: IProps) {
  return (
    <>
      <dl className="max-w-md text-gray-900 divide-y divide-gray-200 dark:text-white dark:divide-gray-700">
        {props.notes.map(note => {
          return (
            <div key={note.id} className="flex flex-col pb-3">
              <dt className="mb-1 text-gray-500 md:text-lg dark:text-gray-400">Email address</dt>
              <dd className="text-lg font-semibold">yourname@flowbite.com</dd>
            </div>
          )
        })}
      </dl>
    </>
  )
}
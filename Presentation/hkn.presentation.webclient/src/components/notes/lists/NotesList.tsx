import { INoteDTO } from "../../../models/INoteDTO"
import SimpleNoteSummary from "../displays/SimpleNoteSummary";

interface IProps {
  notes: INoteDTO[];
}

export default function NotesList(props: IProps) {
  return (
    <>
      <ol className="relative border-l border-gray-200 dark:border-gray-700"> 
        {props.notes.map(note => {
          return (
            <li key={note.id} className="mb-10 ml-6">
              <SimpleNoteSummary note={note} />
            </li>
          )
        })}
      </ol>
    </>
  )
}
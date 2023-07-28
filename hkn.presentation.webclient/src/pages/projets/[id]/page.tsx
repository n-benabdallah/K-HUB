import { useLoaderData, Params, useParams } from "react-router-dom";
import useSWR from 'swr';
import { IProjetDTO } from "../../../models/IProjetDTO";
import SimpleLoader from "../../../components/loaders/SimpleLoader";
import NotesList from "../../../components/notes/lists/NotesList";
import { INoteDTO } from "../../../models/INoteDTO";
import AddNoteToProjetForm from "../../../components/notes/forms/AddNoteToProjetForm";

export default function ProjetPage() {
  const {projetId} = useParams();
  const { data: dataProjet, error: errorProjet } = useSWR<IProjetDTO>(`/projets/${projetId}`);
  const { data: dataNotes, error: errorNotes } = useSWR<INoteDTO[]>(dataProjet ? `/projets/${projetId}/notes` : null);

  if(!dataProjet && !errorProjet) {
    return (
      <SimpleLoader />
    )
  }

  return (
    <>
      <div className='flex flex-col gap-4 items-center'>
        <h1 className='text-3xl uppercase font-bold text-center'>{dataProjet!.nom}</h1>
        <caption>{new Date(dataProjet!.createdAt).toLocaleDateString()}</caption>
        <div className='max-w-xl w-full'>
          <AddNoteToProjetForm projetId={dataProjet!.id} />
        </div>
        {dataNotes ? 
          <NotesList notes={dataNotes} />
        : null}
      </div>
    </>
  )
}
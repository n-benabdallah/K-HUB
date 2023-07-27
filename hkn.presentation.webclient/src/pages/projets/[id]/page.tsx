import { useQuery } from "react-query";
import { useLoaderData, Params, useParams } from "react-router-dom";
import { API_URL } from "../../../environment";
import { IProjetDTO } from "../../../models/IProjetDTO";
import SimpleLoader from "../../../components/loaders/SimpleLoader";
import NotesList from "../../../components/notes/lists/NotesList";
import { INoteDTO } from "../../../models/INoteDTO";
import AddNoteToProjetForm from "../../../components/notes/forms/AddNoteToProjetForm";
import { AuthenticationContext } from "../../../contexts/AuthenticationContext";
import { useContext } from "react";

export default function ProjetPage() {
  const { email } = useContext(AuthenticationContext);
  const {projetId} = useParams();
  const queryProjet = useQuery<IProjetDTO>({ queryKey: [`/projets/${projetId}`, email]});
  const queryNotes = useQuery<INoteDTO[]>({ queryKey: [`/projets/${projetId}/notes`, email], enabled: queryProjet.isSuccess});

  if(queryProjet.isLoading) {
    return (
      <SimpleLoader />
    )
  }

  return (
    <>
      <div className='flex flex-col gap-4 items-center'>
        <h1 className='text-3xl uppercase font-bold text-center'>{queryProjet.data!.nom}</h1>
        <caption>{new Date(queryProjet.data!.createdAt).toLocaleDateString()}</caption>
        <div className='max-w-xl'>
          <AddNoteToProjetForm projetId={queryProjet.data!.id} />
        </div>
        {queryNotes.isSuccess ? 
          <NotesList notes={queryNotes.data!} />
        : null}
      </div>
    </>
  )
}
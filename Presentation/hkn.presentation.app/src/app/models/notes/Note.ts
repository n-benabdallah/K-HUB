import { NoteCriticite } from "./NoteCriticite";
import { NoteStatut } from "./NoteStatut";
import { NoteVisibilite } from "./NoteVisibilite";

export interface Note {
    Id: string;
    ModuleId: string;
    Statut: NoteStatut | NoteStatut.Brouillon;
    Visibilite: NoteVisibilite;
    Criticite: NoteCriticite | NoteCriticite.Normal;
    Commentaire: string;
    PublicationDate: Date;
}
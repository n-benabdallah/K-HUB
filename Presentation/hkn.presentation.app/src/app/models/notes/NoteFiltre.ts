import { NoteCriticite } from "./NoteCriticite";
import { NoteStatut } from "./NoteStatut";
import { NoteVisibilite } from "./NoteVisibilite";

export class NoteFiltre {
    statut?: NoteStatut | null;
    visibilite?: NoteVisibilite | null;
    criticite?: NoteCriticite | null;
    commentaire?: string | null;
    inclureSupprime?: boolean | null;
    //publicationDate: Date;

    constructor(init?: NoteFiltre) {
        this.statut = init?.statut;
        this.visibilite = init?.visibilite;
        this.criticite = init?.criticite;
        this.commentaire = init?.commentaire;
        this.inclureSupprime = init?.inclureSupprime;
        //this.publicationDate = init?.publicationDate!;
    }
}

export class FiltrerNoteQuery {
    filtre?: NoteFiltre = undefined;

    constructor(filtre?: FiltrerNoteQuery) {
        if (filtre) {
            this.filtre = filtre.filtre;
        }
    }
}
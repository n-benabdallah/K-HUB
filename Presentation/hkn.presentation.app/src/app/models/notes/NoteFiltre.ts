import { NoteCriticiteEnum } from "./NoteCriticiteEnum";
import { NoteStatutEnum } from "./NoteStatutEnum";
import { NoteVisibiliteEnum } from "./NoteVisibiliteEnum";

export class NoteFiltre {
    statut?: NoteStatutEnum | null | string;
    visibilite?: NoteVisibiliteEnum | null | string;
    criticite?: NoteCriticiteEnum | null | string;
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
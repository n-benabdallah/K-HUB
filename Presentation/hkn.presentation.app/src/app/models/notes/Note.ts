import { NoteCriticite } from "./NoteCriticite";
import { NoteStatut } from "./NoteStatut";
import { NoteVisibilite } from "./NoteVisibilite";

export class Note {
    id: string;
    moduleId: string;
    statut: NoteStatut | NoteStatut.Brouillon;
    visibilite: NoteVisibilite;
    criticite: NoteCriticite | NoteCriticite.Normal;
    commentaire: string;
    publicationDate: Date;

    constructor(init?: Note) {
        this.id = init?.id!;
        this.moduleId = init?.moduleId!;
        this.statut = init?.statut!;
        this.visibilite = init?.visibilite!;
        this.criticite = init?.criticite!;
        this.commentaire = init?.commentaire!;
        this.publicationDate = init?.publicationDate!;
    }
}

export class CreerNoteCommand {
    statut: string = ''
    visibilite: string = '';
    criticite: string = '';
    commentaire: string = '';
    publicationDate: Date | null = null;
    coucheMetier: string = '';
    coucheMetierId: string = '';
    module: string = '';

    constructor(command?: CreerNoteCommand) {
        if (command) {
            this.statut = command.statut;
            this.visibilite = command.visibilite;
            this.criticite = command.criticite;
            this.commentaire = command.commentaire;
            this.publicationDate = command.publicationDate;
            this.coucheMetier = command.coucheMetier;
            this.coucheMetierId = command.coucheMetierId;
            this.module = command.module;
        }
    }
}

export class ModifierNoteCommand {
    note?: Note = undefined;

    constructor(note?: ModifierNoteCommand) {
        if (note) {
            this.note = note.note;
        }
    }
}
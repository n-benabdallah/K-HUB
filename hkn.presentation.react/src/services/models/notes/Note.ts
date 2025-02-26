import { LienNoteCoucheMetierEnum } from "./LienNoteCoucheMetierEnum";
import { LienNoteModuleEnum } from "./LienNoteModuleEnum";
import { NoteCriticiteEnum } from "./NoteCriticiteEnum";
import { NoteStatutEnum } from "./NoteStatutEnum";
import { NoteVisibiliteEnum } from "./NoteVisibiliteEnum";

export class Note {
    id: string;
    moduleId: string;
    statut: NoteStatutEnum | undefined | string;
    visibilite: NoteVisibiliteEnum | string | undefined;
    criticite: NoteCriticiteEnum | undefined | string;
    commentaire: string | undefined;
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
    statut: NoteStatutEnum | string = ''
    visibilite: NoteVisibiliteEnum | string = '';
    criticite: NoteCriticiteEnum | string = '';
    commentaire: string = '';
    publicationDate: Date | null = null;
    coucheMetier: LienNoteCoucheMetierEnum | string = '';
    coucheMetierId: string = '';
    module: LienNoteModuleEnum | string = '';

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
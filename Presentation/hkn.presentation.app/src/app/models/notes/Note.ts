import { NoteCriticite } from "./NoteCriticite";
import { NoteStatut } from "./NoteStatut";
import { NoteVisibilite } from "./NoteVisibilite";

export class Note {
    Id: string;
    ModuleId: string;
    Statut: NoteStatut | NoteStatut.Brouillon;
    Visibilite: NoteVisibilite;
    Criticite: NoteCriticite | NoteCriticite.Normal;
    Commentaire: string;
    PublicationDate: Date;

    constructor(init?: Note) {
        this.Id = init?.Id!;
        this.ModuleId = init?.ModuleId!;
        this.Statut = init?.Statut!;
        this.Visibilite = init?.Visibilite!;
        this.Criticite = init?.Criticite!;
        this.Commentaire = init?.Commentaire!;
        this.PublicationDate = init?.PublicationDate!;
    }
}

export class CreerNoteCommand {
    Statut: string = ''
    Visibilite: string = '';
    Criticite: string = '';
    Commentaire: string = '';
    PublicationDate: Date | null = null;
    CoucheMetier: string = '';
    CoucheMetierId: string = '';
    Module: string = '';

    constructor(command?: CreerNoteCommand) {
        if (command) {
            this.Statut = command.Statut;
            this.Visibilite = command.Visibilite;
            this.Criticite = command.Criticite;
            this.Commentaire = command.Commentaire;
            this.PublicationDate = command.PublicationDate;
            this.CoucheMetier = command.CoucheMetier;
            this.CoucheMetierId = command.CoucheMetierId;
            this.Module = command.Module;
        }
    }
}

export class ModifierNoteCommand {
    Note?: Note = undefined;

    constructor(note?: ModifierNoteCommand) {
        if (note) {
            this.Note = note.Note;
        }
    }
}
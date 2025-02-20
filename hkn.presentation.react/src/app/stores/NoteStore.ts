import { makeAutoObservable } from "mobx";
import agent from "../api/agent";
import { FiltrerLienNoteCommand, LienNote } from "../models/notes/LienNote";
import { CreerNoteCommand, ModifierNoteCommand, Note } from "../models/notes/Note";

export default class NoteStore {
    note: Note | undefined;
    lienNote: LienNote | undefined;
    liensNotes: LienNote[] | undefined;

    constructor() {
        makeAutoObservable(this)
    }

    recupererNoteFeature = async (id: string) => {
        try {
            const note = await agent.Notes.recupererNote(id);
            this.lienNote = note;
            this.note = note.note;
        } catch (error) {
            console.log(error);
        }
    }

    listerNotesFeature = async (inclureSupprime: boolean) => {
        try {
            const liensNotes = await agent.Notes.listerNotes(inclureSupprime);
            this.liensNotes = liensNotes;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerLiensNotesFeature = async (command: FiltrerLienNoteCommand) => {
        try {
            const filtre = NoteStore.filtreLienNoteToString(command);
            const liensNotes = await agent.Notes.filtrerLiensNotes(filtre);
            this.liensNotes = liensNotes;
        } catch (error) {
            console.log(error);
        }
    }

    creerNoteFeature = async (command: CreerNoteCommand) => {
        try {
            const note = await agent.Notes.creerNote(command);
            //router.navigate(`/notes/${note.id}`);
            this.note = note;
        } catch (error) {
            console.log(error);
        } 
    }

    modifierNoteFeature = async (command: ModifierNoteCommand) => {

        try {
            const note = await agent.Notes.modifierNote(command);
            //router.navigate(`/notes/${note.id}`);
            this.note = note;
        } catch (error) {
            console.log(error);
        }
    }

    supprimerNoteFeature = async (id: string) => {
        try {
            const note = await agent.Notes.supprimerNote(id);
            this.note = note;
        } catch (error) {
            console.log(error);
        }
    }

    restaurerNoteFeature = async (id: string) => {
        try {
            const note = await agent.Notes.restaurerNote(id);
            this.note = note;
        } catch (error) {
            console.log(error);
        }
    }

    publierNoteFeature = async (id: string) => {
        try {
            const note = await agent.Notes.publierNote(id);
            this.note = note;
        } catch (error) {
            console.log(error);
        }
    }

    static filtreLienNoteToString = (command: FiltrerLienNoteCommand) => {
        let filtre = "";
        filtre += (command.statut != undefined ? ("Statut=" + command.statut + "&") : "");
        filtre += (command.visibilite != undefined ? ("Visibilite=" + command.visibilite + "&") : "");
        filtre += (command.criticite != undefined ? ("Criticite=" + command.criticite + "&") : "");
        filtre += (command.commentaire != undefined ? ("Commentaire=" + command.commentaire + "&") : "");
        filtre += (command.publicationDate != undefined ? ("PublicationDate=" + command.publicationDate + "&") : "");
        filtre += (command.coucheMetier != undefined ? ("CoucheMetier=" + command.coucheMetier + "&") : "");
        filtre += (command.coucheMetierId != undefined ? ("CoucheMetierId=" + command.coucheMetierId + "&") : "");
        filtre += (command.module != undefined ? ("Module=" + command.module + "&") : "");
        filtre += (command.creationDate != undefined ? ("CreationDate=" + command.creationDate + "&") : "");
        filtre += (command.modificationDate != undefined ? ("ModificationDate=" + command.modificationDate + "&") : "");
        filtre += (command.suppressionDate != undefined ? ("SuppressionDate=" + command.suppressionDate + "&") : "");
        filtre += (command.inclureSupprime != undefined ? ("InclureSupprime=" + command.inclureSupprime + "&") : "");
        filtre += (command.suppressionToken != undefined ? ("SuppressionToken=" + command.suppressionToken + "&") : "");
        filtre += (command.intervalleDateDebut != undefined ? ("IntervalleDateDebut=" + command.intervalleDateDebut + "&") : "");
        filtre += (command.intervalleDateFin != undefined ? ("IntervalleDateFin=" + command.intervalleDateFin + "&") : "");

        return filtre;
    }
}
import { makeAutoObservable } from "mobx";
import agent from "../api/agent";
import { LienNote } from "../models/notes/LienNote";
import { CreerNoteCommand, ModifierNoteCommand, Note } from "../models/notes/Note";

export default class NoteStore {
    note: Note | undefined;
    lienNote: LienNote | undefined;
    liensNotes: LienNote[] | undefined;

    constructor() {
        makeAutoObservable(this)
    }
    // TODO : remettre les noms en fr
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

    filtrerNotesFeature = async (filtre: string) => {
        try {
            const liensNotes = await agent.Notes.filtrerNotes(filtre);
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
}
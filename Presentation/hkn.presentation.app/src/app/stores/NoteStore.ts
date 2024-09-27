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
    loadNote = async (id: string) => {
        try {
            const note = await agent.Notes.get(id);
            this.lienNote = note;
            this.note = note.note;
        } catch (error) {
            console.log(error);
        }
    }

    listAllNotes = async (inclureSupprime: boolean) => {
        try {
            const liensNotes = await agent.Notes.list(inclureSupprime);
            this.liensNotes = liensNotes;
        } catch (error) {
            console.log(error);
        }
    }

    filterNotes = async (filtre: string) => {
        try {
            const liensNotes = await agent.Notes.filter(filtre);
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

    updateNote = async (command: ModifierNoteCommand) => {

        try {
            const note = await agent.Notes.update(command);
            //router.navigate(`/notes/${note.id}`);
            this.note = note;
        } catch (error) {
            console.log(error);
        }
    }

    deleteNote = async (id: string) => {
        try {
            const note = await agent.Notes.supprimerNote(id);
            this.note = note;
        } catch (error) {
            console.log(error);
        }
    }

    restoreNote = async (id: string) => {
        try {
            const note = await agent.Notes.restore(id);
            this.note = note;
        } catch (error) {
            console.log(error);
        }
    }

    publishNote = async (id: string) => {
        try {
            const note = await agent.Notes.publish(id);
            this.note = note;
        } catch (error) {
            console.log(error);
        }
    }
}
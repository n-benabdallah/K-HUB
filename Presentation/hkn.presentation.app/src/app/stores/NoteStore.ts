import { makeAutoObservable } from "mobx"
import { CreerNoteCommand, ModifierNoteCommand, Note } from "../models/notes/Note"
import agent from "../api/agent";
import { router } from "../router/Routes";
import { LienNote } from "../models/notes/LienNote";

export default class NoteStore {
    note: Note | undefined;
    liensNotes: LienNote[] | undefined;

    constructor() {
        makeAutoObservable(this)
    }

    loadNote = async (id: string) => {
        try {
            const note = await agent.Notes.get(id);
            this.note = note;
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

    createNote = async (command: CreerNoteCommand) => {
        try {
            const note = await agent.Notes.create(command);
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
            const note = await agent.Notes.delete(id);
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
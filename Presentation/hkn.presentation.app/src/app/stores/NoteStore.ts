import { makeAutoObservable } from "mobx"
import { CreerNoteCommand, ModifierNoteCommand, Note } from "../models/notes/Note"
import agent from "../api/agent";
import { router } from "../router/Routes";

export default class NoteStore {
    note: Note | undefined;
    notes: Note[] | undefined;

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

    listAllNotes = async () => {
        try {
            const notes = await agent.Notes.list();
            this.notes = notes;
        } catch (error) {
            console.log(error);
        }
    }

    createNote = async (command: CreerNoteCommand) => {
        try {
            const note = await agent.Notes.create(command);
            router.navigate(`/notes/${note.id}`);
            this.note = note;
        } catch (error) {
            console.log(error);
        } 
    }

    updateNote = async (command: ModifierNoteCommand) => {

        try {
            const note = await agent.Notes.update(command);
            router.navigate(`/notes/${note.id}`);
            this.note = note;
        } catch (error) {
            console.log(error);
        }
    }

    deleteNote = async (id: string) => {
        try {
            await agent.Notes.delete(id);

        } catch (error) {
            console.log(error);
        }
    }

}
import { makeAutoObservable, runInAction } from "mobx"
import { CreerNoteCommand, ModifierNoteCommand, Note } from "../models/notes/Note"
import agent from "../api/agent";

export default class NoteStore {
    note: Note;

    constructor() {
        makeAutoObservable(this)
    }

    loadNote = async (id: string) => {
        try {
            const note = await agent.Notes.get(id);
            runInAction(() => {
                this.note = note;
            });
        } catch (error) {
            console.log(error);
        }
    }

    createNote = async (command: CreerNoteCommand) => {
        try {
            const note = await agent.Notes.create(command);
            runInAction(() => {
                this.note = note;
            });
        } catch (error) {
            console.log(error);
        }
    }

    updateNote = async (command: ModifierNoteCommand) => {

        try {
            const note = await agent.Notes.update(command);
            runInAction(() => {
                if (note.Id) {
                }
            })

        } catch (error) {
            console.log(error);
        }
    }

    deleteNote = async (id: string) => {
        try {
            await agent.Notes.delete(id);
            runInAction(() => {
            })

        } catch (error) {
            console.log(error);
        }
    }

}
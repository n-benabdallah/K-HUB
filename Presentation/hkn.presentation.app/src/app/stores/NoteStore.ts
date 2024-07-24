import { makeAutoObservable, reaction, runInAction } from "mobx"
import { CreerNoteCommand, ModifierNoteCommand, Note } from "../models/notes/Note"
import agent from "../api/agent";

export default class NoteStore {
    noteRegistry = new Map<string, Note>();
    selectedNote: Note | undefined = undefined;
    editMode = false;
    predicate = new Map().set('all', true);

    constructor() {
        makeAutoObservable(this)
        //
        reaction(
            () => this.predicate.keys(),
            () => {
                this.noteRegistry.clear();
                //this.loadNotes();
            }
        )
    }
    //
    setPredicate = (predicate: string, value: string | Date) => {
        const resetPredicate = () => {
            this.predicate.forEach((_, key) => {
                if (key !== 'startDate') this.predicate.delete(key);
            })
        }
        switch (predicate) {
            case 'all':
                resetPredicate();
                this.predicate.set('all', true);
                break;
            case 'isGoing':
                resetPredicate();
                this.predicate.set('isGoing', true);
                break;
            case 'isHost':
                resetPredicate();
                this.predicate.set('isHost', true);
                break;
            case 'startDate':
                this.predicate.delete('startDate');
                this.predicate.set('startDate', value);
                break;
        }
    }

    loadNote = async (id: string) => {
        let note = this.getNote(id);
        if (note) {
            this.selectedNote = note;
            return note;
        }
        else {
            try {
                note = await agent.Notes.get(id);
                this.setNote(note);
                runInAction(() => this.selectedNote = note);
                return note;
            } catch (error) {
                console.log(error);
            }
        }
    }

    private getNote = (id: string) => {
        return this.noteRegistry.get(id);
    }

    private setNote = (note: Note) => {
        //const user = store.userStore.user;
        //if (user) {
        //    note.isGoing = note.attendees!.some(a => a.username === user.username);
        //    note.isHost = note.hostUsername === user.username;
        //    note.host = note.attendees?.find(x => x.username === note.hostUsername);
        //}
        //note.date = new Date(note.date!)
        this.noteRegistry.set(note.Id, note);
    }

    createNote = async (command: CreerNoteCommand) => {
        try {
            const note = await agent.Notes.create(command);
            const newNote = new Note(note);
            this.setNote(newNote);
            runInAction(() => {
                this.selectedNote = newNote;
            })

        } catch (error) {
            console.log(error);
        }
    }

    updateNote = async (command: ModifierNoteCommand) => {

        try {
            const note = await agent.Notes.update(command);
            runInAction(() => {
                if (note.Id) {
                    const updatedNote = { ...this.getNote(note.Id), ...note }
                    this.noteRegistry.set(note.Id, updatedNote as Note)
                    this.selectedNote = updatedNote as Note;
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
                this.noteRegistry.delete(id);
            })

        } catch (error) {
            console.log(error);
        }
    }

    //updateAttendance = async () => {
    //    const user = store.userStore.user;
    //    this.loading = true;
    //    try {
    //        await agent.Notes.attend(this.selectedNote!.id);
    //        runInAction(() => {
    //            if (this.selectedNote?.isGoing) {
    //                this.selectedNote.attendees = this.selectedNote.attendees?.filter(a => a.username !== user?.username);
    //                this.selectedNote.isGoing = false;
    //            } else {
    //                const attendee = new Profile(user!);
    //                this.selectedNote?.attendees?.push(attendee);
    //                this.selectedNote!.isGoing = true;
    //            }
    //            this.noteRegistry.set(this.selectedNote!.id, this.selectedNote!);
    //        })
    //    } catch (error) {
    //        console.log(error);
    //    } finally {
    //        runInAction(() => this.loading = false);
    //    }
    //}

    //cancelNoteToggle = async () => {
    //    this.loading = true;

    //    try {
    //        await agent.Notes.attend(this.selectedNote?.id!);
    //        runInAction(() => {
    //            this.selectedNote!.isCancelled = !this.selectedNote?.isCancelled;
    //            this.noteRegistry.set(this.selectedNote?.id!, this.selectedNote!);
    //        })
    //    } catch (error) {
    //        console.log(error);
    //    } finally {
    //        runInAction(() => {
    //            this.loading = false;
    //        })
    //    }
    //}

    clearSelectedNote = () => {
        this.selectedNote = undefined;
    }

    //updateAttendeeFollowing = (username: string) => {
    //    this.noteRegistry.forEach(note => {
    //        note.attendees.forEach(attendee => {
    //            if (attendee.username == username) {
    //                attendee.following ? attendee.followersCount-- : attendee.followersCount++;
    //                attendee.following = !attendee.following;
    //            }
    //        })
    //    })
    //}
}
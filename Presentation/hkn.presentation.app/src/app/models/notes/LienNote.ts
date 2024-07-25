import { LienNoteCoucheMetier } from "./LienNoteCoucheMetier";
import { LienNoteModule } from "./LienNoteModule";
import { Note } from "./Note";

export interface LienNote {
    id: string;
    moduleId: string;
    module: LienNoteModule;
    coucheMetier: LienNoteCoucheMetier;
    coucheMetierId: string;
    note: Note;

    creationDate: Date;
    modificationDate: Date;
    suppressionDate: Date | null;
    estSupprime: boolean | null;
    suppressionToken: string | null;

    creationUserId: string;
    modificationUserId: string;
    suppressionUserId: string | null;
}
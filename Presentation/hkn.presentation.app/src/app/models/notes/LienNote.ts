import { LienNoteCoucheMetier } from "./LienNoteCoucheMetier";
import { LienNoteModule } from "./LienNoteModule";
import { Note } from "./Note";

export interface LienNote {
    Id: string;
    ModuleId: string;
    Module: LienNoteModule;
    CoucheMetier: LienNoteCoucheMetier;
    CoucheMetierId: string;
    Note: Note;

    CreationDate: Date;
    ModificationDate: Date;
    SuppressionDate: Date | null;
    EstSupprime: boolean | null;
    SuppressionToken: string | null;

    CreationUserId: string;
    ModificationUserId: string;
    SuppresionUserId: string | null;
}
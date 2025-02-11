import { LienNoteCoucheMetierEnum } from "./LienNoteCoucheMetierEnum";
import { LienNoteModuleEnum } from "./LienNoteModuleEnum";
import { Note } from "./Note";

export interface LienNote {
    id: string;
    moduleId: string;
    module: LienNoteModuleEnum | string;
    coucheMetier: LienNoteCoucheMetierEnum | string;
    coucheMetierId: string;
    note: Note;

    creationDate: Date;
    modificationDate: Date;
    suppressionDate: Date | null;
    estSupprime: boolean ;
    suppressionToken: string | null;

    creationUserId: string;
    modificationUserId: string;
    suppressionUserId: string | null;
}
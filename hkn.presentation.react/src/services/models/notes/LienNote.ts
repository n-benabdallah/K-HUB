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

export class FiltrerLienNoteCommand {
    statut: string | undefined = undefined;
    visibilite: string | undefined = undefined;
    criticite: string | undefined = undefined;
    commentaire: string | undefined = undefined;
    publicationDate: Date | undefined = undefined;
    coucheMetier: string | LienNoteCoucheMetierEnum | undefined = undefined;
    coucheMetierId: string | undefined = undefined;
    module: string | undefined = undefined;
    creationDate: Date | undefined = undefined;
    modificationDate: Date | undefined = undefined;
    suppressionDate: Date | undefined = undefined;
    inclureSupprime: boolean | undefined = undefined;
    suppressionToken: string | undefined = undefined;
    intervalleDateDebut: Date | undefined = undefined;
    intervalleDateFin: Date | undefined = undefined;

    constructor(command?: FiltrerLienNoteCommand) {
        if (command) {
            this.statut = command.statut;
            this.visibilite = command.visibilite;
            this.criticite = command.criticite;
            this.commentaire = command.commentaire;
            this.publicationDate = command.publicationDate;
            this.coucheMetier = command.coucheMetier;
            this.coucheMetierId = command.coucheMetierId;
            this.module = command.module;
            this.creationDate = command.creationDate;
            this.modificationDate = command.modificationDate;
            this.suppressionDate = command.suppressionDate;
            this.inclureSupprime = command.inclureSupprime;
            this.suppressionToken = command.suppressionToken;
            this.intervalleDateDebut = command.intervalleDateDebut;
            this.intervalleDateFin = command.intervalleDateFin;
        }
    }
}
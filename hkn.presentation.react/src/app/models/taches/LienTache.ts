import { FiltrerLienNoteCommand } from "../notes/LienNote";
import { LienTacheCoucheMetierEnum } from "./LienTacheCoucheMetierEnum";
import { LienTacheModuleEnum } from "./LienTacheModuleEnum";
import { Tache } from "./Tache";

export interface LienTache {
    id: string;
    moduleId: string;
    module: LienTacheModuleEnum | string;
    coucheMetier: LienTacheCoucheMetierEnum | string;
    coucheMetierId: string;
    tache: Tache;

    creationDate: Date;
    modificationDate: Date;
    suppressionDate: Date | null;
    estSupprime: boolean;
    suppressionToken: string | null;

    creationUserId: string;
    modificationUserId: string;
    suppressionUserId: string | null;
}
export class FiltrerLienTacheCommand {
    coucheMetier: string | LienTacheCoucheMetierEnum | undefined = undefined;
    coucheMetierId: string | undefined = undefined;
    createurId: string | undefined = undefined;
    titre: string | undefined = undefined;
    statut: string | undefined = undefined;
    criticite: string | undefined = undefined;
    type: string | undefined = undefined;;
    categorie: string | undefined = undefined;
    personneAffecteeId: string | undefined = undefined;
    inclureSupprime: boolean | undefined = undefined;
    suppressionDate: Date | undefined = undefined;
    publicationDate: Date | undefined = undefined;
    intervalleDateDebut: Date | undefined = undefined;
    intervalleDateFin: Date | undefined = undefined;
    affectationDate: Date | undefined = undefined;
    debutTraitementDate: Date | undefined = undefined;
    finTraitementDate: Date | undefined = undefined;
    filtreNote: FiltrerLienNoteCommand | undefined = undefined;

    constructor(command?: FiltrerLienTacheCommand) {
        if (command) {
            this.coucheMetier = command.coucheMetier;
            this.coucheMetierId = command.coucheMetierId;
            this.createurId = command.createurId;
            this.personneAffecteeId = command.personneAffecteeId;
            this.titre = command.titre;
            this.statut = command.statut;
            this.criticite = command.criticite;
            this.categorie = command.categorie;
            this.suppressionDate = command.suppressionDate;
            this.publicationDate = command.publicationDate;
            this.inclureSupprime = command.inclureSupprime;
            this.intervalleDateDebut = command.intervalleDateDebut;
            this.intervalleDateFin = command.intervalleDateFin;
            this.affectationDate = command.affectationDate;
            this.debutTraitementDate = command.debutTraitementDate;
            this.finTraitementDate = command.finTraitementDate;
            this.filtreNote = command.filtreNote;
        }
    }
}
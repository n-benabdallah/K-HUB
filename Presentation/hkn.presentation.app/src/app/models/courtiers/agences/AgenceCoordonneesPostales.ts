import { CoordonneesPostales } from "../common/CoordonneesPostales";
import { CoordonneesPostalesType } from "../common/CoordonneesPostalesType";
 
export class AgenceCoordonneesPostales extends CoordonneesPostales {
    id: string;
    agenceId: string;
    type: CoordonneesPostalesType;

    creationDate: Date;
    modificationDate: Date;
    suppressionDate: Date;
    estSupprime: boolean;
    suppressionToken: string;

    estActif: boolean;
    debutDate: Date;
    finDate: Date | undefined;

    constructor(init?: AgenceCoordonneesPostales) {
        super(init);
        this.id = init?.id!;
        this.agenceId = init?.agenceId!;
        this.type = init?.type!;
        this.creationDate = init?.creationDate!;
        this.modificationDate = init?.modificationDate!;
        this.suppressionDate = init?.suppressionDate!;
        this.estSupprime = init?.estSupprime!;
        this.suppressionToken = init?.suppressionToken!;
        this.estActif = init?.estActif!;
        this.debutDate = init?.debutDate!;
        this.finDate = init?.finDate!;
    }
}
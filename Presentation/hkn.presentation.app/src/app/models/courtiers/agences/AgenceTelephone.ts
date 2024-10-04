import { Telephone } from "../common/Telephone";
import { TelephoneFonction } from "../common/TelephoneFonction";

export class AgenceTelephone extends Telephone {
    id: string;
    agenceId: string;
    fonction: TelephoneFonction;

    creationDate: Date;
    modificationDate: Date;
    suppressionDate: Date;
    estSupprime: boolean;
    suppressionToken: string;

    constructor(init?: AgenceTelephone) {
        super(init);
        this.id = init?.id!;
        this.agenceId = init?.agenceId!;
        this.fonction = init?.fonction!;
        this.creationDate = init?.creationDate!;
        this.modificationDate = init?.modificationDate!;
        this.suppressionDate = init?.suppressionDate!;
        this.estSupprime = init?.estSupprime!;
        this.suppressionToken = init?.suppressionToken!;
    }
}
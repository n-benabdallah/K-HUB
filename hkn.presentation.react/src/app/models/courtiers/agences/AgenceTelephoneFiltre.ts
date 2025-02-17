import { TelephoneFiltre } from "../common/TelephoneFiltre";
import { TelephoneFonctionEnum } from "../common/TelephoneFonctionEnum";

export class AgenceTelephoneFiltre extends TelephoneFiltre {
    agenceId: string;
    fonction: TelephoneFonctionEnum | string;

    creationDate: Date;
    modificationDate: Date;
    suppressionDate: Date;
    estSupprime: boolean;
    suppressionToken: string;

    constructor(init?: AgenceTelephoneFiltre) {
        super(init);
        this.agenceId = init?.agenceId!;
        this.fonction = init?.fonction!;
        this.creationDate = init?.creationDate!;
        this.modificationDate = init?.modificationDate!;
        this.suppressionDate = init?.suppressionDate!;
        this.estSupprime = init?.estSupprime!;
        this.suppressionToken = init?.suppressionToken!;
    }
}
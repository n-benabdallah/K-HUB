import { EmailFiltre } from "../common/EmailFiltre";
import { EmailFonctionEnum } from "../common/EmailFonctionEnum";

export class AgenceEmailFiltre extends EmailFiltre {
    agenceId: string;
    fonction: EmailFonctionEnum | string;

    creationDate: Date;
    modificationDate: Date;
    suppressionDate: Date;
    estSupprime: boolean;
    suppressionToken: string;

    constructor(init?: AgenceEmailFiltre) {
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
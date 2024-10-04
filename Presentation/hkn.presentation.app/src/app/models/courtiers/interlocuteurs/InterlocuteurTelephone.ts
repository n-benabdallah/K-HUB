import { Telephone } from "../common/Telephone";
import { TelephoneFonction } from "../common/TelephoneFonction";

export class InterlocuteurTelephone extends Telephone {
    id: string;
    interlocuteurId: string;
    fonction: TelephoneFonction;

    creationDate: Date;
    modificationDate: Date;
    suppressionDate: Date;
    estSupprime: boolean;
    suppressionToken: string;

    creationUserId: string;
    modificationUserId: string;
    suppressionUserId: string | undefined;

    constructor(init?: InterlocuteurTelephone) {
        super(init);
        this.id = init?.id!;
        this.interlocuteurId = init?.interlocuteurId!;
        this.fonction = init?.fonction!;
        this.creationDate = init?.creationDate!;
        this.modificationDate = init?.modificationDate!;
        this.suppressionDate = init?.suppressionDate!;
        this.estSupprime = init?.estSupprime!;
        this.suppressionToken = init?.suppressionToken!;
        this.creationUserId = init?.creationUserId!;
        this.modificationUserId = init?.modificationUserId!;
        this.suppressionUserId = init?.suppressionUserId!;
    }
}
import { AgenceStatutEnum } from "./AgenceStatutEnum";
import { AgenceTypeEnum } from "./AgenceTypeEnum";

export class AgenceFiltre {
    type: AgenceTypeEnum | string;
    nomCommercial: string | undefined;
    orias: string;
    siren: string;
    statut: AgenceStatutEnum | string | undefined;
    capitalSocial: number | undefined;
    rcs: string | undefined;
    compagnieId: string;

    creationDate: Date;
    modificationDate: Date;
    suppressionDate: Date | undefined;
    estSupprime: boolean;
    suppressionToken: string;

    creationUserId: string;
    modificationUserId: string;
    suppressionUserId: string | undefined;

    constructor(init?: AgenceFiltre) {
        this.type = init?.type!;
        this.nomCommercial = init?.nomCommercial!;
        this.orias = init?.orias!;
        this.siren = init?.siren!;
        this.statut = init?.statut!;
        this.capitalSocial = init?.capitalSocial!;
        this.rcs = init?.rcs!;
        this.compagnieId = init?.compagnieId!;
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

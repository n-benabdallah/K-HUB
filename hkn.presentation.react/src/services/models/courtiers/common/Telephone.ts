import { TelephoneFonctionEnum } from "./TelephoneFonctionEnum";

export class Telephone {
    libelle: string;
    numeroTelephone: string | undefined;
    fonction: TelephoneFonctionEnum | string;

    constructor(init?: Telephone) {
        this.libelle = init?.libelle!;
        this.numeroTelephone = init?.numeroTelephone!;
        this.fonction = init?.fonction!;
    }
}
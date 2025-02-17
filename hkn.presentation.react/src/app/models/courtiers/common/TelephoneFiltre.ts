import { TelephoneFonctionEnum } from "./TelephoneFonctionEnum";

export class TelephoneFiltre {
    libelle: string;
    numeroTelephone: string | undefined;
    fonction: TelephoneFonctionEnum | string;

    constructor(init?: TelephoneFiltre) {
        this.libelle = init?.libelle!;
        this.numeroTelephone = init?.numeroTelephone!;
        this.fonction = init?.fonction!;
    }
}
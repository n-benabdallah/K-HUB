import { TelephoneFonction } from "./TelephoneFonction";

export class Telephone {
    libelle: string;
    numeroTelephone: string;
    fonction: TelephoneFonction;

    constructor(init?: Telephone) {
        this.libelle = init?.libelle!;
        this.numeroTelephone = init?.numeroTelephone!;
        this.fonction = init?.fonction!;
    }
}
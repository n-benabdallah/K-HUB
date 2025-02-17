import { EmailFonctionEnum } from "./EmailFonctionEnum";

export class EmailFiltre {
    libelle: string;
    adresseMail: string | undefined;
    fonction: EmailFonctionEnum | string;

    constructor(init?: EmailFiltre) {
        this.libelle = init?.libelle!;
        this.adresseMail = init?.adresseMail!;
        this.fonction = init?.fonction!;
    }
}
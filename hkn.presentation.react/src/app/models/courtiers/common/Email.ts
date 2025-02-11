import { EmailFonctionEnum } from "./EmailFonctionEnum";

export class Email {
    libelle: string;
    adresseMail: string | undefined;
    fonction: EmailFonctionEnum | string;

    constructor(init?: Email) {
        this.libelle = init?.libelle!;
        this.adresseMail = init?.adresseMail!;
        this.fonction = init?.fonction!;
    }
}
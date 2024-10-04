import { EmailFonction } from "./EmailFonction";

export class Email {
    libelle: string;
    adresseMail: string;
    fonction: EmailFonction;

    constructor(init?: Email) {
        this.libelle = init?.libelle!;
        this.adresseMail = init?.adresseMail!;
        this.fonction = init?.fonction!;
    }
}
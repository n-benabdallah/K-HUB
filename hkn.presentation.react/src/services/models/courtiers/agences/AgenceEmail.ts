import { Email } from "../common/Email";
import { EmailFonctionEnum } from "../common/EmailFonctionEnum";

export class AgenceEmail extends Email {
    id: string;
    agenceId: string;
    fonction: EmailFonctionEnum | string;

    creationDate: Date;
    modificationDate: Date;
    suppressionDate: Date;
    estSupprime: boolean;
    suppressionToken: string;

    constructor(init?: AgenceEmail) {
        super(init);
        this.id = init?.id!;
        this.agenceId = init?.agenceId!;
        this.fonction = init?.fonction!;
        this.creationDate = init?.creationDate!;
        this.modificationDate = init?.modificationDate!;
        this.suppressionDate = init?.suppressionDate!;
        this.estSupprime = init?.estSupprime!;
        this.suppressionToken = init?.suppressionToken!;
    }
}

export class AjouterAgenceEmailCommand {
    agenceId: string = ''
    libelle: string = '';
    adresseMail: undefined | string = '';
    fonction: string | EmailFonctionEnum = EmailFonctionEnum.Defaut;

    constructor(command?: AjouterAgenceEmailCommand) {
        if (command) {
            this.agenceId = command.agenceId;
            this.libelle = command.libelle;
            this.adresseMail = command.adresseMail;
            this.fonction = command.fonction;
        }
    }
}

export class ModifierAgenceEmailCommand {
    email?: AgenceEmail = undefined;

    constructor(email?: ModifierAgenceEmailCommand) {
        if (email) {
            this.email = email.email;
        }
    }
}

export class FiltrerAgenceEmailCommand {
    agenceId: string | undefined = undefined;
    adresseMail: string | undefined = undefined;
    inclureSupprime: boolean | undefined = undefined;

    constructor(command?: FiltrerAgenceEmailCommand) {
        if (command) {
            this.agenceId = command.agenceId;
            this.adresseMail = command.adresseMail;
            this.inclureSupprime = command.inclureSupprime;
        }
    }
}
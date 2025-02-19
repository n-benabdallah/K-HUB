import { Email } from "../common/Email";
import { EmailFonctionEnum } from "../common/EmailFonctionEnum";

export class InterlocuteurEmail extends Email {
    id: string;
    interlocuteurId: string;
    fonction: EmailFonctionEnum | string;

    creationDate: Date;
    modificationDate: Date;
    suppressionDate: Date;
    estSupprime: boolean;
    suppressionToken: string;

    creationUserId: string;
    modificationUserId: string;
    suppressionUserId: string | undefined;

    constructor(init?: InterlocuteurEmail) {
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

export class AjouterInterlocuteurEmailCommand {
    interlocuteurId: string = ''
    libelle: string = '';
    adresseMail: string = '';
    fonction: EmailFonctionEnum = EmailFonctionEnum.Defaut;

    constructor(command?: AjouterInterlocuteurEmailCommand) {
        if (command) {
            this.interlocuteurId = command.interlocuteurId;
            this.libelle = command.libelle;
            this.adresseMail = command.adresseMail;
            this.fonction = command.fonction;
        }
    }
}

export class ModifierInterlocuteurEmailCommand {
    email?: InterlocuteurEmail = undefined;

    constructor(email?: ModifierInterlocuteurEmailCommand) {
        if (email) {
            this.email = email.email;
        }
    }
}

export class FiltrerInterlocuteurEmailCommand {
    interlocuteurId: string | undefined = undefined;
    adresseMail: string | undefined = undefined;
    inclureSupprime: boolean | undefined = undefined;

    constructor(command?: FiltrerInterlocuteurEmailCommand) {
        if (command) {
            this.interlocuteurId = command.interlocuteurId;
            this.adresseMail = command.adresseMail;
            this.inclureSupprime = command.inclureSupprime;
        }
    }
}
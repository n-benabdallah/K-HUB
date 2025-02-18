import { Telephone } from "../common/Telephone";
import { TelephoneFonctionEnum } from "../common/TelephoneFonctionEnum";

export class InterlocuteurTelephone extends Telephone {
    id: string;
    interlocuteurId: string;
    fonction: TelephoneFonctionEnum | string;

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

export class AjouterInterlocuteurTelephoneCommand {
    interlocuteurId: string = ''
    libelle: string = '';
    numeroTelephone: string = '';
    fonction: TelephoneFonctionEnum = TelephoneFonctionEnum.Defaut;

    constructor(command?: AjouterInterlocuteurTelephoneCommand) {
        if (command) {
            this.interlocuteurId = command.interlocuteurId;
            this.libelle = command.libelle;
            this.numeroTelephone = command.numeroTelephone;
            this.fonction = command.fonction;
        }
    }
}

export class ModifierInterlocuteurTelephoneCommand {
    telephone?: InterlocuteurTelephone = undefined;

    constructor(telephone?: ModifierInterlocuteurTelephoneCommand) {
        if (telephone) {
            this.telephone = telephone.telephone;
        }
    }
}

export class FiltrerInterlocuteurTelephoneCommand {
    interlocuteurId: string | undefined = undefined;
    libelle: string | undefined = undefined;
    numeroTelephone: string | undefined = undefined;
    fonction: TelephoneFonctionEnum | undefined = undefined;
    creationDate: Date | undefined = undefined;
    modificationDate: Date | undefined = undefined;
    suppressionDate: Date | undefined = undefined;
    estSupprime: boolean | undefined = undefined;
    suppressionToken: string | undefined = undefined;
    creationUserId: string | undefined = undefined;
    modificationUserId: string | undefined = undefined;
    suppressionUserId: string | undefined = undefined;

    constructor(command?: FiltrerInterlocuteurTelephoneCommand) {
        if (command) {
            this.interlocuteurId = command.interlocuteurId;
            this.libelle = command.libelle;
            this.numeroTelephone = command.numeroTelephone;
            this.fonction = command.fonction;
            this.creationDate = command.creationDate;
            this.modificationDate = command.modificationDate;
            this.suppressionDate = command.suppressionDate;
            this.estSupprime = command.estSupprime;
            this.suppressionToken = command.suppressionToken;
            this.creationUserId = command.creationUserId;
            this.modificationUserId = command.modificationUserId;
            this.suppressionUserId = command.suppressionUserId;
        }
    }
}
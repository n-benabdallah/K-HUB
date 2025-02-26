import { Telephone } from "../common/Telephone";
import { TelephoneFonctionEnum } from "../common/TelephoneFonctionEnum";

export class AgenceTelephone extends Telephone {
    id: string;
    agenceId: string;
    fonction: TelephoneFonctionEnum | string;

    creationDate: Date;
    modificationDate: Date;
    suppressionDate: Date;
    estSupprime: boolean;
    suppressionToken: string;

    constructor(init?: AgenceTelephone) {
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

export class AjouterAgenceTelephoneCommand {
    agenceId: string = ''
    libelle: string = '';
    numeroTelephone: undefined | string = '';
    fonction: string | TelephoneFonctionEnum = TelephoneFonctionEnum.Defaut;

    constructor(command?: AjouterAgenceTelephoneCommand) {
        if (command) {
            this.agenceId = command.agenceId;
            this.libelle = command.libelle;
            this.numeroTelephone = command.numeroTelephone;
            this.fonction = command.fonction;
        }
    }
}

export class ModifierAgenceTelephoneCommand {
    telephone?: AgenceTelephone = undefined;

    constructor(telephone?: ModifierAgenceTelephoneCommand) {
        if (telephone) {
            this.telephone = telephone.telephone;
        }
    }
}

export class FiltrerAgenceTelephoneCommand {
    agenceId: string | undefined = undefined;
    numeroTelephone: string | undefined = undefined;
    creationDate: Date | undefined = undefined;
    inclureSupprime: boolean | undefined = undefined;

    constructor(command?: FiltrerAgenceTelephoneCommand) {
        if (command) {
            this.agenceId = command.agenceId;
            this.numeroTelephone = command.numeroTelephone;
            this.creationDate = command.creationDate;
            this.inclureSupprime = command.inclureSupprime;
        }
    }
}
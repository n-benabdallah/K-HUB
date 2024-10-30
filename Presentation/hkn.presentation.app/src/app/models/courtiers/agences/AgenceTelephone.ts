import { Telephone } from "../common/Telephone";
import { TelephoneFonction } from "../common/TelephoneFonction";

export class AgenceTelephone extends Telephone {
    id: string;
    agenceId: string;
    fonction: TelephoneFonction;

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
    numeroTelephone: string = '';
    fonction: TelephoneFonction = TelephoneFonction.Defaut;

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
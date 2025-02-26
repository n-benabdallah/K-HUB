import { Agence } from "../agences/Agence";
import { InterlocuteurCiviliteEnum } from "./InterlocuteurCiviliteEnum";
import { FiltrerInterlocuteurEmailCommand, InterlocuteurEmail } from "./InterlocuteurEmail";
import { InterlocuteurRoleEnum } from "./InterlocuteurRoleEnum";
import { InterlocuteurStatutEnum } from "./InterlocuteurStatutEnum";
import { FiltrerInterlocuteurTelephoneCommand, InterlocuteurTelephone } from "./InterlocuteurTelephone";

export class Interlocuteur {
    id: string;
    agenceId: string;
    nom: string;
    prenom: string;
    civilite: InterlocuteurCiviliteEnum | string;
    role: InterlocuteurRoleEnum | string;
    statut: InterlocuteurStatutEnum | string;
    nomPrenom: string;

    agence: Agence;
    email: InterlocuteurEmail | undefined;
    telephone: InterlocuteurTelephone | undefined;

    creationDate: Date;
    modificationDate: Date;
    suppressionDate: Date | undefined;
    estSupprime: boolean;
    suppressionToken: string;

    creationUserId: string;
    modificationUserId: string;
    suppressionUserId: string | undefined;

    constructor(init?: Interlocuteur) {
        this.id = init?.id!;
        this.agenceId = init?.agenceId!;
        this.nom = init?.nom!;
        this.prenom = init?.prenom!;
        this.civilite = init?.civilite!;
        this.role = init?.role!;
        this.statut = init?.statut!;
        this.nomPrenom = init?.nomPrenom!;
        this.agence = init?.agence!;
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

export class AjouterInterlocuteurCommand {
    agenceId: string = '';
    nom: string = '';
    prenom: string = '';
    civilite: InterlocuteurCiviliteEnum | string = '';
    role: InterlocuteurRoleEnum | string = '';
    statut: InterlocuteurStatutEnum | string = '';

    constructor(command?: AjouterInterlocuteurCommand) {
        if (command) {
            this.agenceId = command.agenceId;
            this.nom = command.nom;
            this.prenom = command.prenom;
            this.civilite = command.civilite;
            this.role = command.role;
            this.statut = command.statut;
        }
    }
}

export class ModifierInterlocuteurCommand {
    interlocuteur?: Interlocuteur = undefined;

    constructor(interlocuteur?: ModifierInterlocuteurCommand) {
        if (interlocuteur) {
            this.interlocuteur = interlocuteur.interlocuteur;
        }
    }
}

export class FiltrerInterlocuteurCommand {
    id: string | undefined = undefined;
    agenceId: string | undefined = undefined;
    nom: string | undefined = undefined;
    prenom: string | undefined = undefined;
    civilite: InterlocuteurCiviliteEnum | string | undefined = undefined;
    role: InterlocuteurRoleEnum | string | undefined = undefined;
    statut: InterlocuteurStatutEnum | string | undefined = undefined;
    emailFiltre: FiltrerInterlocuteurEmailCommand | undefined = undefined; 
    telephoneFiltre: FiltrerInterlocuteurTelephoneCommand | undefined = undefined; 
    creationDate: Date | undefined = undefined;
    inclureSupprime: boolean | undefined = undefined;

    constructor(command?: FiltrerInterlocuteurCommand) {
        if (command) {
            this.id = command.id;
            this.agenceId = command.agenceId;
            this.nom = command.nom;
            this.prenom = command.prenom;
            this.civilite = command.civilite;
            this.role = command.role;
            this.statut = command.statut;
            this.emailFiltre = command.emailFiltre;
            this.telephoneFiltre = command.telephoneFiltre;
            this.creationDate = command.creationDate;
            this.inclureSupprime = command.inclureSupprime;
        }
    }
}

export class EchangerRepresentantLegalCommand {
    ancienRepresentantLegalId?: string = undefined; 
    nouveauRepresentantLegalId?: string = undefined;

    constructor(command?: EchangerRepresentantLegalCommand) {
        if (command) {
            this.ancienRepresentantLegalId = command.ancienRepresentantLegalId;
            this.nouveauRepresentantLegalId = command.nouveauRepresentantLegalId;
        }
    }
}
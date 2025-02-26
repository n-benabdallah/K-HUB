import { FiltrerInterlocuteurCommand } from "../interlocuteurs/Interlocuteur";
import { AgenceCompagnie } from "./AgenceCompagnie";
import { FiltrerAgenceCoordonneesBancairesCommand } from "./AgenceCoordonneesBancaires";
import { FiltrerAgenceCoordonneesPostalesCommand } from "./AgenceCoordonneesPostales";
import { FiltrerAgenceEmailCommand } from "./AgenceEmail";
import { FiltrerAgenceMomentCleCommand } from "./AgenceMomentCle";
import { AgenceStatutEnum } from "./AgenceStatutEnum";
import { FiltrerAgenceTelephoneCommand } from "./AgenceTelephone";
import { AgenceTypeEnum } from "./AgenceTypeEnum";

export class Agence {
    id: string;
    type: AgenceTypeEnum | string;
    raisonSociale: string | undefined;
    nomCommercial: string | undefined;
    orias: string;
    siren: string;
    statut: AgenceStatutEnum | string | undefined;
    capitalSocial: number | undefined;
    rcs: string | undefined;
    compagnieId: string;
    compagnie: AgenceCompagnie;

    creationDate: Date;
    modificationDate: Date;
    suppressionDate: Date | undefined;
    estSupprime: boolean;
    suppressionToken: string;

    creationUserId: string;
    modificationUserId: string;
    suppressionUserId: string | undefined;
    
    constructor(init?: Agence) {
        this.id = init?.id!;
        this.type = init?.type!;
        this.raisonSociale = init?.raisonSociale!;
        this.nomCommercial = init?.nomCommercial!;
        this.orias = init?.orias!;
        this.siren = init?.siren!;
        this.statut = init?.statut!;
        this.capitalSocial = init?.capitalSocial!;
        this.rcs = init?.rcs!;
        this.compagnieId = init?.compagnieId!;
        this.compagnie = init?.compagnie!;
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

export class AjouterAgenceCommand {
    type: AgenceTypeEnum | string = '';
    raisonSociale: string = '';
    nomCommercial: string = '';
    orias: string = '';
    siren: string = '';
    compagnieId: string = '';
    statut: string = '';
    capitalSocial: string = '';
    rcs: string = '';

    constructor(command?: AjouterAgenceCommand) {
        if (command) {
            this.type = command.type;
            this.raisonSociale = command.raisonSociale;
            this.nomCommercial = command.nomCommercial;
            this.orias = command.orias;
            this.siren = command.siren;
            this.compagnieId = command.compagnieId;
            this.statut = command.statut;
            this.capitalSocial = command.capitalSocial;
            this.rcs = command.rcs;
        }
    }
}

export class ModifierAgenceCommand {
    agence?: Agence = undefined;

    constructor(agence?: ModifierAgenceCommand) {
        if (agence) {
            this.agence = agence.agence;
        }
    }
}

export class FiltrerAgenceCommand {
    groupementId: string | undefined = undefined;
    type: AgenceTypeEnum | string | undefined = undefined;
    nomCommercial: string | undefined = undefined;
    orias: string | undefined = undefined;
    siren: string | undefined = undefined;
    compagnieId: string | undefined = undefined;
    statut: string | undefined = undefined;
    capitalSocial: string | undefined = undefined;
    rcs: string | undefined = undefined;
    inclureSupprime: boolean | undefined = undefined;
    //compagnieFiltre: FiltrerAgenceCompagnieCommand | undefined = undefined;
    emailFiltre: FiltrerAgenceEmailCommand | undefined = undefined;
    telephoneFiltre: FiltrerAgenceTelephoneCommand | undefined = undefined;
    coordonneesBancairesFiltre: FiltrerAgenceCoordonneesBancairesCommand | undefined = undefined;
    coordonneesPostalesFiltre: FiltrerAgenceCoordonneesPostalesCommand | undefined = undefined;
    momentCleFiltre: FiltrerAgenceMomentCleCommand | undefined = undefined;
    interlocuteurFiltre: FiltrerInterlocuteurCommand | undefined = undefined;


    constructor(command: FiltrerAgenceCommand) {
        if (command) {
            this.groupementId = command.groupementId;
            this.type = command.type;
            this.nomCommercial = command.nomCommercial;
            this.orias = command.orias;
            this.siren = command.siren;
            this.compagnieId = command.compagnieId;
            this.statut = command.statut;
            this.capitalSocial = command.capitalSocial;
            this.rcs = command.rcs;
            this.compagnieId = command.compagnieId;
            this.inclureSupprime = command.inclureSupprime;
            //this.compagnieFiltre = command.compagnieFiltre;
            this.emailFiltre = command.emailFiltre;
            this.telephoneFiltre = command.telephoneFiltre;
            this.coordonneesBancairesFiltre = command.coordonneesBancairesFiltre;
            this.coordonneesPostalesFiltre = command.coordonneesPostalesFiltre;
            this.momentCleFiltre = command.momentCleFiltre;
            this.interlocuteurFiltre = command.interlocuteurFiltre;
        }
    }
}
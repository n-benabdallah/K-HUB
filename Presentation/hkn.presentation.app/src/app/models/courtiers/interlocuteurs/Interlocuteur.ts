import { Agence } from "../agences/Agence";
import { InterlocuteurCivilite } from "./InterlocuteurCivilite";
import { InterlocuteurRole } from "./InterlocuteurRole";
import { InterlocuteurStatut } from "./InterlocuteurStatut";

export class Interlocuteur {
    id: string;
    agenceId: string;
    nom: string;
    prenom: string;
    civilite: InterlocuteurCivilite;
    role: InterlocuteurRole;
    statut: InterlocuteurStatut;

    agence: Agence;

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
    type: string = ''
    raisonSociale: string = '';
    nomCommercial: string = '';
    orias: string = '';
    siren: Date | null = null;
    compagnieId: string = '';
    statut: string = '';
    capitalSocial: string = '';
    rcs: string = '';

    constructor(command?: AjouterInterlocuteurCommand) {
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

export class ModifierInterlocuteurCommand {
    interlocuteur?: Interlocuteur = undefined;

    constructor(interlocuteur?: ModifierInterlocuteurCommand) {
        if (interlocuteur) {
            this.interlocuteur = interlocuteur.interlocuteur;
        }
    }
}
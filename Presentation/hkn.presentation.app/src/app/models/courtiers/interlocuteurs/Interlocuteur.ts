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
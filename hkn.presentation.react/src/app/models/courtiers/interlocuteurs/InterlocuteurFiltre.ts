import { InterlocuteurCiviliteEnum } from "./InterlocuteurCiviliteEnum";
import { InterlocuteurEmail } from "./InterlocuteurEmail";
import { InterlocuteurRoleEnum } from "./InterlocuteurRoleEnum";
import { InterlocuteurStatutEnum } from "./InterlocuteurStatutEnum";
import { InterlocuteurTelephone } from "./InterlocuteurTelephone";

export class InterlocuteurFiltre {
    id: string;
    agenceId: string;
    nom: string;
    prenom: string;
    civilite: InterlocuteurCiviliteEnum | string;
    role: InterlocuteurRoleEnum | string;
    statut: InterlocuteurStatutEnum | string;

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

    constructor(init?: InterlocuteurFiltre) {
        this.id = init?.id!;
        this.agenceId = init?.agenceId!;
        this.nom = init?.nom!;
        this.prenom = init?.prenom!;
        this.civilite = init?.civilite!;
        this.role = init?.role!;
        this.statut = init?.statut!;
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

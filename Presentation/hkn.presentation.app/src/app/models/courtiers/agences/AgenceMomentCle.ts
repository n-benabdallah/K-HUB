import { AgenceEvenement } from "./AgenceEvenement";

export class AgenceMomentCle {
    id: string;
    agenceId: string;
    evenement: AgenceEvenement;
    evenementDate: Date;

    constructor(init?: AgenceMomentCle) {
        this.id = init?.id!;
        this.agenceId = init?.agenceId!;
        this.evenement = init?.evenement!;
        this.evenementDate = init?.evenementDate!;
    }
}
import { EvenementEnum } from "./AgenceEvenementEnum";

export class AgenceMomentCleFiltre {
    agenceId: string;
    evenement: EvenementEnum | string;
    evenementDate: Date;

    constructor(init?: AgenceMomentCleFiltre) {
        this.agenceId = init?.agenceId!;
        this.evenement = init?.evenement!;
        this.evenementDate = init?.evenementDate!;
    }
}
import { EvenementEnum } from "./AgenceEvenementEnum";

export class AgenceMomentCle {
    id: string;
    agenceId: string;
    evenement: EvenementEnum | string;
    evenementDate: Date;

    constructor(init?: AgenceMomentCle) {
        this.id = init?.id!;
        this.agenceId = init?.agenceId!;
        this.evenement = init?.evenement!;
        this.evenementDate = init?.evenementDate!;
    }
}

export class FiltrerAgenceMomentCleCommand {
    agenceId: string | undefined = undefined;
    moment: EvenementEnum | string | undefined = undefined;
    debutDate: Date | undefined = undefined;
    finDate: Date | undefined = undefined;

    constructor(command?: FiltrerAgenceMomentCleCommand) {
        if (command) {
            this.agenceId = command.agenceId;
            this.moment = command.moment;
            this.debutDate = command.debutDate;
            this.finDate = command.finDate;
        }
    }
}
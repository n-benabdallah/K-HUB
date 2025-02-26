import { CoordonneesBancaires } from "../common/CoordonneesBancaires";
import { CoordonneesBancairesTypeEnum } from "../common/CoordonneesBancairesTypeEnum";

export class AgenceCoordonneesBancaires extends CoordonneesBancaires {
    id: string;
    agenceId: string;

    creationDate: Date;
    modificationDate: Date;
    suppressionDate: Date | undefined;
    estSupprime: boolean;
    suppressionToken: string;
    
    estActif: boolean;
    debutDate: Date;
    finDate: Date | undefined;

    constructor(init?: AgenceCoordonneesBancaires) {
        super(init);
        this.id = init?.id!;
        this.agenceId = init?.agenceId!;
        this.creationDate = init?.creationDate!;
        this.modificationDate = init?.modificationDate!;
        this.suppressionDate = init?.suppressionDate!;
        this.estSupprime = init?.estSupprime!;
        this.suppressionToken = init?.suppressionToken!;
        this.estActif = init?.estActif!;
        this.debutDate = init?.debutDate!;
        this.finDate = init?.finDate!;
    }
}

export class AjouterAgenceCoordonneesBancairesCommand {
    agenceId: string = ''
    type: string | CoordonneesBancairesTypeEnum = CoordonneesBancairesTypeEnum.Defaut;
    titulaire: string = '';
    domiciliation: string = '';
    iban: string = '';
    bic: string = '';

    constructor(command?: AjouterAgenceCoordonneesBancairesCommand) {
        if (command) {
            this.agenceId = command.agenceId;
            this.type = command.type;
            this.titulaire = command.titulaire;
            this.domiciliation = command.domiciliation;
            this.iban = command.iban;
            this.bic = command.bic;
        }
    }
}

export class ModifierAgenceCoordonneesBancairesCommand {
    coordonneesBancaires?: AgenceCoordonneesBancaires = undefined;

    constructor(coordonneesBancaires?: ModifierAgenceCoordonneesBancairesCommand) {
        if (coordonneesBancaires) {
            this.coordonneesBancaires = coordonneesBancaires.coordonneesBancaires;
        }
    }
}

export class FiltrerAgenceCoordonneesBancairesCommand {
    agenceId: string | undefined = undefined;
    type: string | CoordonneesBancairesTypeEnum | undefined = undefined;
    iban: string | undefined = undefined;
    inclureSupprime: boolean | undefined = undefined;
    inclureNonActif: boolean | undefined = undefined;
    debutDate: Date | undefined = undefined;
    finDate: Date | undefined = undefined;

    constructor(command?: FiltrerAgenceCoordonneesBancairesCommand) {
        if (command) {
            this.agenceId = command.agenceId;
            this.type = command.type;
            this.iban = command.iban;
            this.inclureSupprime = command.inclureSupprime;
            this.inclureNonActif = command.inclureNonActif;
            this.debutDate = command.debutDate;
            this.finDate = command.finDate;
        }
    }
}
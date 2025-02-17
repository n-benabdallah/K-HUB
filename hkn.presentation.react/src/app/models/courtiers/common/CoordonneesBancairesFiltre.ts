import { CoordonneesBancairesTypeEnum } from "./CoordonneesBancairesTypeEnum";

export class CoordonneesBancairesFiltre {
    titulaire: string;
    domiciliation: string;
    iban: string;
    bic: string;
    type: CoordonneesBancairesTypeEnum | string;

    constructor(init?: CoordonneesBancairesFiltre) {
        this.titulaire = init?.titulaire!;
        this.domiciliation = init?.domiciliation!;
        this.iban = init?.iban!;
        this.bic = init?.bic!;
        this.type = init?.type!;
    }
}
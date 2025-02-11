import { CoordonneesBancairesTypeEnum } from "./CoordonneesBancairesTypeEnum";

export class CoordonneesBancaires {
    titulaire: string;
    domiciliation: string;
    iban: string;
    bic: string;
    type: CoordonneesBancairesTypeEnum | string;

    constructor(init?: CoordonneesBancaires) {
        this.titulaire = init?.titulaire!;
        this.domiciliation = init?.domiciliation!;
        this.iban = init?.iban!;
        this.bic = init?.bic!;
        this.type = init?.type!;
    }
}
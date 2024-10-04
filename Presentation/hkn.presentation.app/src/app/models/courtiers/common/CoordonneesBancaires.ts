import { CoordonneesBancairesType } from "./CoordonneesBancairesType";

export class CoordonneesBancaires {
    titulaire: string;
    domiciliation: string;
    iban: string;
    bic: string;
    type: CoordonneesBancairesType;

    constructor(init?: CoordonneesBancaires) {
        this.titulaire = init?.titulaire!;
        this.domiciliation = init?.domiciliation!;
        this.iban = init?.iban!;
        this.bic = init?.bic!;
        this.type = init?.type!;
    }
}
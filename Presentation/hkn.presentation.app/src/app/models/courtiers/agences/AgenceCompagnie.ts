export class AgenceCompagnie {
    id: string;
    libelle: string;

    constructor(init?: AgenceCompagnie) {
        this.id = init?.id!;
        this.libelle = init?.libelle!;
    }
}
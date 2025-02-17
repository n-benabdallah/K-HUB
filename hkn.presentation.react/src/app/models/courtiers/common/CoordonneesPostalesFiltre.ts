export class CoordonneesPostalesFiltre {
    numeroVoie: number | undefined;
    bis: string | undefined;
    typeVoie: string | undefined;
    libelleVoie: string | undefined;
    complementAdresse: string | undefined;
    codeCommune: string | undefined;
    codePostal: string | undefined;
    libelleCommune: string | undefined;
    cedex: string | undefined;
    codePaysEtranger: string | undefined;
    adresse: string;
    latitude: string;
    longitude: string;

    constructor(init?: CoordonneesPostalesFiltre) {
        this.numeroVoie = init?.numeroVoie!;
        this.bis = init?.bis!;
        this.typeVoie = init?.typeVoie!;
        this.libelleVoie = init?.libelleVoie!;
        this.complementAdresse = init?.complementAdresse!;
        this.codeCommune = init?.codeCommune!;
        this.codePostal = init?.codePostal!;
        this.libelleCommune = init?.libelleCommune!;
        this.cedex = init?.cedex!;
        this.codePaysEtranger = init?.codePaysEtranger!;
        this.adresse = init?.adresse!;
        this.latitude = init?.latitude!;
        this.longitude = init?.longitude!;
    }
}
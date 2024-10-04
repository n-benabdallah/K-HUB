export class CoordonneesPostales {
    numeroVoie: number;
    bis: string;
    typeVoie: string;
    libelleVoie: string;
    complementAdresse: string;    
    codeCommune: string;
    codePostal: string;
    libelleCommune: string;
    cedex: string;
    codePaysEtranger: string;
    adresse: string;
    latitude: string;
    longitude: string;

    constructor(init?: CoordonneesPostales) {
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
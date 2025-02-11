import { CoordonneesPostales } from "../common/CoordonneesPostales";
import { CoordonneesPostalesTypeEnum } from "../common/CoordonneesPostalesTypeEnum";
 
export class AgenceCoordonneesPostales extends CoordonneesPostales {
    id: string;
    agenceId: string;
    type: CoordonneesPostalesTypeEnum | string;

    creationDate: Date;
    modificationDate: Date;
    suppressionDate: Date;
    estSupprime: boolean;
    suppressionToken: string;

    estActif: boolean;
    debutDate: Date;
    finDate: Date | undefined;

    constructor(init?: AgenceCoordonneesPostales) {
        super(init);
        this.id = init?.id!;
        this.agenceId = init?.agenceId!;
        this.type = init?.type!;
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

export class AjouterAgenceCoordonneesPostalesCommand {
    agenceId: string = '';
    numeroVoie: undefined | number ;
    type: string | CoordonneesPostalesTypeEnum = CoordonneesPostalesTypeEnum.Defaut;
    bis: undefined | string = '';
    typeVoie: undefined | string = '';
    libelleVoie: undefined | string = '';
    complementAdresse: undefined | string = '';
    codeCommune: undefined | string = '';
    codePostal: undefined | string = '';
    libelleCommune: undefined | string = '';
    cedex: undefined | string = '';
    codePaysEtranger: undefined | string = '';
    adresse: string = '';
    latitude: string = '';
    longitude: string = '';

    constructor(command?: AjouterAgenceCoordonneesPostalesCommand) {
        if (command) {
            this.agenceId = command.agenceId;
            this.numeroVoie = command.numeroVoie;
            this.type = command.type;
            this.bis = command.bis;
            this.typeVoie = command.typeVoie;
            this.libelleVoie = command.libelleVoie;
            this.complementAdresse = command.complementAdresse;
            this.codeCommune = command.codeCommune;
            this.codePostal = command.codePostal;
            this.libelleCommune = command.libelleCommune;
            this.cedex = command.cedex;
            this.codePaysEtranger = command.codePaysEtranger;
            this.adresse = command.adresse;
            this.latitude = command.latitude;
            this.longitude = command.longitude;
        }
    }
}

export class ModifierAgenceCoordonneesPostalesCommand {
    coordonneesPostales?: AgenceCoordonneesPostales = undefined;

    constructor(coordonneesPostales?: ModifierAgenceCoordonneesPostalesCommand) {
        if (coordonneesPostales) {
            this.coordonneesPostales = coordonneesPostales.coordonneesPostales;
        }
    }
}
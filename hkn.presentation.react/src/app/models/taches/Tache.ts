import { LienTacheCoucheMetierEnum } from "./LienTacheCoucheMetierEnum";
import { TacheCategorieEnum } from "./TacheCategorieEnum";
import { TacheCriticiteEnum } from "./TacheCriticiteEnum";
import { TacheStatutEnum } from "./TacheStatutEnum";
import { TacheTypeEnum } from "./TacheTypeEnum";

export class Tache {
    id: string;
    moduleId: string;
    personneAffecteeId: string | undefined;
    titre: string | undefined;
    description: string | undefined;
    statut: TacheStatutEnum | string | undefined;
    criticite: TacheCriticiteEnum | string | undefined;
    type: TacheTypeEnum | string | undefined | undefined;
    categorie: TacheCategorieEnum | string | undefined;
    publicationDate: Date;
    affectationDate: Date | undefined;
    debutTraitementDate: Date;
    finTraitementDate: Date;

    constructor(init?: Tache) {
        this.id = init?.id!;
        this.moduleId = init?.moduleId!;
        this.personneAffecteeId = init?.personneAffecteeId!;
        this.titre = init?.titre!;
        this.description = init?.description!;
        this.statut = init?.statut!;
        this.criticite = init?.criticite!;
        this.type = init?.type!;
        this.categorie = init?.categorie!;
        this.publicationDate = init?.publicationDate!;
        this.affectationDate = init?.affectationDate!;
        this.debutTraitementDate = init?.debutTraitementDate!;
        this.finTraitementDate = init?.finTraitementDate!;
    }
}

export class CreerTacheCommand {
    personneAffecteeId: string | undefined = '';
    titre: string = '';
    description: string = '';
    statut: string = '';
    criticite: string = '';
    type: string = '';
    categorie: string = '';
    module: string = '';
    createurID: string = '';
    coucheMetier: LienTacheCoucheMetierEnum | string = '';
    coucheMetierId: string = '';

    constructor(command?: CreerTacheCommand) {
        if (command) {
            this.personneAffecteeId = command.personneAffecteeId;
            this.titre = command.titre;
            this.description = command.description;
            this.statut = command.statut;
            this.criticite = command.criticite;
            this.categorie = command.categorie;
            this.module = command.module;
            this.createurID = command.createurID;
            this.coucheMetier = command.coucheMetier;
            this.coucheMetierId = command.coucheMetierId;
        }
    }
}

export class ModifierTacheCommand {
    tache?: Tache = undefined;

    constructor(tache?: ModifierTacheCommand) {
        if (tache) {
            this.tache = tache.tache;
        }
    }
}


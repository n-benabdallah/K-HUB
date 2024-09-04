import { TacheCategorie } from "./TacheCategorie";
import { TacheCriticite } from "./TacheCriticite";
import { TacheStatut } from "./TacheStatut";
import { TacheType } from "./TacheType";

export class Tache {
    id: string;
    moduleId: string;
    personneAffecteeId: string | undefined;
    titre: string;
    description: string;
    statut: TacheStatut | TacheStatut.Brouillon;
    criticite: TacheCriticite | TacheCriticite.Normal;
    type: TacheType;
    categorie: TacheCategorie;
    publicationDate: Date;
    affectationDate: Date;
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
    coucheMetier: string = '';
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

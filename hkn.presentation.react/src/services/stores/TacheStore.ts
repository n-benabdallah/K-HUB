import { makeAutoObservable } from "mobx";
import agent from "../api/agent";
import { FiltrerLienTacheCommand, LienTache } from "../models/taches/LienTache";
import { CreerTacheCommand, ModifierTacheCommand, Tache } from "../models/taches/Tache";
import NoteStore from "./NoteStore";

export default class TacheStore {
    tache: Tache | undefined;
    lienTache: LienTache | undefined;
    liensTaches: LienTache[] | undefined;

    constructor() {
        makeAutoObservable(this)
    }

    recupererTacheFeature = async (id: string) => {
        try {
            const tache = await agent.Taches.recupererTache(id);
            this.lienTache = tache;
            this.tache = tache.tache;
        } catch (error) {
            console.log(error);
        }
    }

    listerTachesFeature = async (inclureSupprime: boolean) => {
        try {
            const liensTaches = await agent.Taches.listerTaches(inclureSupprime);
            this.liensTaches = liensTaches;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerLiensTachesFeature = async (command: FiltrerLienTacheCommand) => {
        try {
            const filtre = this.filtreLienTacheToString(command);
            const liensTaches = await agent.Taches.filtrerLiensTaches(filtre);
            this.liensTaches = liensTaches;
        } catch (error) {
            console.log(error);
        }
    }

    creerTacheFeature = async (command: CreerTacheCommand) => {
        try {
            const tache = await agent.Taches.creerTache(command);
            //router.navigate(`/taches/${tache.id}`);
            this.tache = tache;
        } catch (error) {
            console.log(error);
        }
    }

    modifierTacheFeature = async (command: ModifierTacheCommand) => {

        try {
            const tache = await agent.Taches.modifierTache(command);
            //router.navigate(`/taches/${tache.id}`);
            this.tache = tache;
        } catch (error) {
            console.log(error);
        }
    }

    supprimerTacheFeature = async (id: string) => {
        try {
            const tache = await agent.Taches.supprimerTache(id);
            this.tache = tache;
        } catch (error) {
            console.log(error);
        }
    }

    restaurerTacheFeature = async (id: string) => {
        try {
            const tache = await agent.Taches.restaurerTache(id);
            this.tache = tache;
        } catch (error) {
            console.log(error);
        }
    }

    filtreLienTacheToString = (command: FiltrerLienTacheCommand) => {
        let filtre = "";
        filtre += (command.coucheMetier != undefined ? ("CoucheMetier=" + command.coucheMetier + "&") : "");
        filtre += (command.coucheMetierId != undefined ? ("CoucheMetierId=" + command.coucheMetierId + "&") : "");
        filtre += (command.createurId != undefined ? ("CreateurId=" + command.createurId + "&") : "");
        filtre += (command.personneAffecteeId != undefined ? ("PersonneAffecteeId=" + command.personneAffecteeId + "&") : "");
        filtre += (command.titre != undefined ? ("Titre=" + command.titre + "&") : "");
        filtre += (command.statut != undefined ? ("Statut=" + command.statut + "&") : "");
        filtre += (command.criticite != undefined ? ("Criticite=" + command.criticite + "&") : "");
        filtre += (command.type != undefined ? ("Type=" + command.type + "&") : "");
        filtre += (command.categorie != undefined ? ("Categorie=" + command.categorie + "&") : "");
        filtre += (command.publicationDate != undefined ? ("PublicationDate=" + command.publicationDate + "&") : "");
        filtre += (command.suppressionDate != undefined ? ("SuppressionDate=" + command.suppressionDate + "&") : "");
        filtre += (command.inclureSupprime != undefined ? ("InclureSupprime=" + command.inclureSupprime + "&") : "");
        filtre += (command.intervalleDateDebut != undefined ? ("IntervalleDateDebut=" + command.intervalleDateDebut + "&") : "");
        filtre += (command.intervalleDateFin != undefined ? ("IntervalleDateFin=" + command.intervalleDateFin + "&") : "");
        filtre += (command.affectationDate != undefined ? ("AffectationDate=" + command.affectationDate + "&") : "");
        filtre += (command.debutTraitementDate != undefined ? ("DebutTraitementDate=" + command.debutTraitementDate + "&") : "");
        filtre += (command.finTraitementDate != undefined ? ("FinTraitementDate=" + command.finTraitementDate + "&") : "");
        filtre += (command.filtreNote != undefined ? NoteStore.filtreLienNoteToString(command.filtreNote) : "");

        return filtre;
    }
}
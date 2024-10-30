import { makeAutoObservable } from "mobx";
import agent from "../api/agent";
import { LienTache } from "../models/taches/LienTache";
import { CreerTacheCommand, ModifierTacheCommand, Tache } from "../models/taches/Tache";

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

    filtrerTachesFeature = async (filtre: string) => {
        try {
            const liensTaches = await agent.Taches.filtrerTaches(filtre);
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
}
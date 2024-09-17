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

    loadTache = async (id: string) => {
        try {
            const tache = await agent.Taches.get(id);
            this.lienTache = tache;
            this.tache = tache.tache;
        } catch (error) {
            console.log(error);
        }
    }

    listAllTaches = async (inclureSupprime: boolean) => {
        try {
            const liensTaches = await agent.Taches.list(inclureSupprime);
            this.liensTaches = liensTaches;
        } catch (error) {
            console.log(error);
        }
    }

    filterTaches = async (filtre: string) => {
        try {
            const liensTaches = await agent.Taches.filter(filtre);
            this.liensTaches = liensTaches;
        } catch (error) {
            console.log(error);
        }
    }

    createTache = async (command: CreerTacheCommand) => {
        try {
            const tache = await agent.Taches.create(command);
            //router.navigate(`/taches/${tache.id}`);
            this.tache = tache;
        } catch (error) {
            console.log(error);
        }
    }

    updateTache = async (command: ModifierTacheCommand) => {

        try {
            const tache = await agent.Taches.update(command);
            //router.navigate(`/taches/${tache.id}`);
            this.tache = tache;
        } catch (error) {
            console.log(error);
        }
    }

    deleteTache = async (id: string) => {
        try {
            const tache = await agent.Taches.delete(id);
            this.tache = tache;
        } catch (error) {
            console.log(error);
        }
    }

    restoreTache = async (id: string) => {
        try {
            const tache = await agent.Taches.restore(id);
            this.tache = tache;
        } catch (error) {
            console.log(error);
        }
    }

    publishTache = async (id: string) => {
        try {
            const tache = await agent.Taches.publish(id);
            this.tache = tache;
        } catch (error) {
            console.log(error);
        }
    }
}
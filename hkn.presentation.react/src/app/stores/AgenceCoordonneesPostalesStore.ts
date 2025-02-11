import { makeAutoObservable } from "mobx";
import agent from "../api/agent";
import { AgenceCoordonneesPostales, AjouterAgenceCoordonneesPostalesCommand, ModifierAgenceCoordonneesPostalesCommand } from "../models/courtiers/agences/AgenceCoordonneesPostales";

export default class AgenceCoordonneesPostalesStore {
    AgenceCoordonneesPostales: AgenceCoordonneesPostales | undefined;
    AgencesCoordonneesPostales: AgenceCoordonneesPostales[] | undefined;

    constructor() {
        makeAutoObservable(this)
    }

    recupererAgenceCoordonneesPostalesFeature = async (agenceId: string, id: string) => {
        try {
            const AgenceCoordonneesPostales = await agent.AgencesCoordonneesPostales.recupererAgenceCoordonneesPostales(agenceId, id);
            this.AgenceCoordonneesPostales = AgenceCoordonneesPostales;
        } catch (error) {
            console.log(error);
        }
    }

    listerAgenceCoordonneesPostalesFeature = async (agenceId: string) => {
        try {
            const AgencesCoordonneesPostales = await agent.AgencesCoordonneesPostales.filtrerAgenceCoordonneesPostales(agenceId, "AgenceId=" + agenceId);
            this.AgencesCoordonneesPostales = AgencesCoordonneesPostales;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerAgenceCoordonneesPostalesFeature = async (agenceId: string, filtre: string) => {
        try {
            const AgencesCoordonneesPostales = await agent.AgencesCoordonneesPostales.filtrerAgenceCoordonneesPostales(agenceId, filtre);
            this.AgencesCoordonneesPostales = AgencesCoordonneesPostales;
        } catch (error) {
            console.log(error);
        }
    }

    ajouterAgenceCoordonneesPostalesFeature = async (agenceId: string, command: AjouterAgenceCoordonneesPostalesCommand) => {
        try {
            const AgenceCoordonneesPostales = await agent.AgencesCoordonneesPostales.ajouterAgenceCoordonneesPostales(agenceId, command);
            this.AgenceCoordonneesPostales = AgenceCoordonneesPostales;
        } catch (error) {
            console.log(error);
        }
    }

    modifierAgenceCoordonneesPostalesFeature = async (agenceId: string, command: ModifierAgenceCoordonneesPostalesCommand) => {

        try {
            const AgenceCoordonneesPostales = await agent.AgencesCoordonneesPostales.modifierAgenceCoordonneesPostales(agenceId, command);
            this.AgenceCoordonneesPostales = AgenceCoordonneesPostales;
        } catch (error) {
            console.log(error);
        }
    }

    supprimerAgenceCoordonneesPostalesFeature = async (agenceId: string, id: string) => {
        try {
            const AgenceCoordonneesPostales = await agent.AgencesCoordonneesPostales.supprimerAgenceCoordonneesPostales(agenceId, id);
            this.AgenceCoordonneesPostales = AgenceCoordonneesPostales;
        } catch (error) {
            console.log(error);
        }
    }

    restaurerAgenceCoordonneesPostalesFeature = async (agenceId: string, id: string) => {
        try {
            const AgenceCoordonneesPostales = await agent.AgencesCoordonneesPostales.restaurerAgenceCoordonneesPostales(agenceId, id);
            this.AgenceCoordonneesPostales = AgenceCoordonneesPostales;
        } catch (error) {
            console.log(error);
        }
    }

    desactiverAgenceCoordonneesPostalesFeature = async (agenceId: string, id: string) => {
        try {
            const AgenceCoordonneesPostales = await agent.AgencesCoordonneesPostales.desactiverAgenceCoordonneesPostales(agenceId, id);
            this.AgenceCoordonneesPostales = AgenceCoordonneesPostales;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerAgencesCoordonneesPostalesFeature = async (filtre: string) => {
        try {
            const AgencesCoordonneesPostales = await agent.AgencesCoordonneesPostales.filtrerAgencesCoordonneesPostales(filtre);
            this.AgencesCoordonneesPostales = AgencesCoordonneesPostales;
        } catch (error) {
            console.log(error);
        }
    }
}
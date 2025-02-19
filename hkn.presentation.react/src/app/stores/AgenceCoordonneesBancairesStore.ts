import { makeAutoObservable } from "mobx";
import agent from "../api/agent";
import { AgenceCoordonneesBancaires, AjouterAgenceCoordonneesBancairesCommand, FiltrerAgenceCoordonneesBancairesCommand, ModifierAgenceCoordonneesBancairesCommand } from "../models/courtiers/agences/AgenceCoordonneesBancaires";

export default class AgenceCoordonneesBancairesStore {
    AgenceCoordonneesBancaires: AgenceCoordonneesBancaires | undefined;
    AgencesCoordonneesBancaires: AgenceCoordonneesBancaires[] | undefined;

    constructor() {
        makeAutoObservable(this)
    }

    recupererAgenceCoordonneesBancairesFeature = async (agenceId: string, id: string) => {
        try {
            const AgenceCoordonneesBancaires = await agent.AgencesCoordonneesBancaires.recupererAgenceCoordonneesBancaires(agenceId, id);
            this.AgenceCoordonneesBancaires = AgenceCoordonneesBancaires;
        } catch (error) {
            console.log(error);
        }
    }

    listerAgenceCoordonneesBancairesFeature = async (agenceId: string) => {
        try {
            const AgencesCoordonneesBancaires = await agent.AgencesCoordonneesBancaires.filtrerAgenceCoordonneesBancaires(agenceId, "AgenceId=" + agenceId);
            this.AgencesCoordonneesBancaires = AgencesCoordonneesBancaires;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerAgenceCoordonneesBancairesFeature = async (agenceId: string, command: FiltrerAgenceCoordonneesBancairesCommand) => {
        try {
            const filtre = AgenceCoordonneesBancairesStore.filtreAgenceCoordonneesBancairesToString(command);
            const AgencesCoordonneesBancaires = await agent.AgencesCoordonneesBancaires.filtrerAgenceCoordonneesBancaires(agenceId, filtre);
            this.AgencesCoordonneesBancaires = AgencesCoordonneesBancaires;
        } catch (error) {
            console.log(error);
        }
    }

    ajouterAgenceCoordonneesBancairesFeature = async (agenceId: string, command: AjouterAgenceCoordonneesBancairesCommand) => {
        try {
            const AgenceCoordonneesBancaires = await agent.AgencesCoordonneesBancaires.ajouterAgenceCoordonneesBancaires(agenceId, command);
            this.AgenceCoordonneesBancaires = AgenceCoordonneesBancaires;
        } catch (error) {
            console.log(error);
        }
    }

    modifierAgenceCoordonneesBancairesFeature = async (agenceId: string, command: ModifierAgenceCoordonneesBancairesCommand) => {

        try {
            const AgenceCoordonneesBancaires = await agent.AgencesCoordonneesBancaires.modifierAgenceCoordonneesBancaires(agenceId, command);
            this.AgenceCoordonneesBancaires = AgenceCoordonneesBancaires;
        } catch (error) {
            console.log(error);
        }
    }

    supprimerAgenceCoordonneesBancairesFeature = async (agenceId: string, id: string) => {
        try {
            const AgenceCoordonneesBancaires = await agent.AgencesCoordonneesBancaires.supprimerAgenceCoordonneesBancaires(agenceId, id);
            this.AgenceCoordonneesBancaires = AgenceCoordonneesBancaires;
        } catch (error) {
            console.log(error);
        }
    }

    restaurerAgenceCoordonneesBancairesFeature = async (agenceId: string, id: string) => {
        try {
            const AgenceCoordonneesBancaires = await agent.AgencesCoordonneesBancaires.restaurerAgenceCoordonneesBancaires(agenceId, id);
            this.AgenceCoordonneesBancaires = AgenceCoordonneesBancaires;
        } catch (error) {
            console.log(error);
        }
    }

    desactiverAgenceCoordonneesBancairesFeature = async (agenceId: string, id: string) => {
        try {
            const AgenceCoordonneesBancaires = await agent.AgencesCoordonneesBancaires.desactiverAgenceCoordonneesBancaires(agenceId, id);
            this.AgenceCoordonneesBancaires = AgenceCoordonneesBancaires;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerAgencesCoordonneesBancairesFeature = async (command: FiltrerAgenceCoordonneesBancairesCommand) => {
        try {
            const filtre = AgenceCoordonneesBancairesStore.filtreAgenceCoordonneesBancairesToString(command);
            const AgencesCoordonneesBancaires = await agent.AgencesCoordonneesBancaires.filtrerAgencesCoordonneesBancaires(filtre);
            this.AgencesCoordonneesBancaires = AgencesCoordonneesBancaires;
        } catch (error) {
            console.log(error);
        }
    }

    static filtreAgenceCoordonneesBancairesToString = (command: FiltrerAgenceCoordonneesBancairesCommand) => {
        let filtre = "";
        filtre += (command.agenceId != undefined ? ("AgenceId=" + command.agenceId + "&") : "");
        filtre += (command.type != undefined ? ("Type=" + command.type + "&") : "");
        filtre += (command.iban != undefined ? ("Iban=" + command.iban + "&") : "");
        filtre += (command.inclureSupprime != undefined ? ("InclureSupprime=" + command.inclureSupprime + "&") : "");
        filtre += (command.inclureNonActif != undefined ? ("InclureNonActif=" + command.inclureNonActif + "&") : "");
        filtre += (command.debutDate != undefined ? ("DebutDate=" + command.debutDate + "&") : "");
        filtre += (command.finDate != undefined ? ("FinDate=" + command.finDate + "&") : "");

        return filtre;
    }
}
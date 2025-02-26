import { makeAutoObservable } from "mobx";
import agent from "../api/agent";
import { AgenceEmail, AjouterAgenceEmailCommand, FiltrerAgenceEmailCommand, ModifierAgenceEmailCommand } from "../models/courtiers/agences/AgenceEmail";

export default class AgenceEmailStore {
    AgenceEmail: AgenceEmail | undefined;
    AgencesEmails: AgenceEmail[] | undefined;

    constructor() {
        makeAutoObservable(this)
    }

    recupererAgenceEmailFeature = async (agenceId: string, id: string) => {
        try {
            const AgenceEmail = await agent.AgencesEmail.recupererAgenceEmail(agenceId, id);
            this.AgenceEmail = AgenceEmail;
        } catch (error) {
            console.log(error);
        }
    }

    listerAgenceEmailsFeature = async (agenceId: string) => {
        try {
            const AgencesEmails = await agent.AgencesEmail.filtrerAgenceEmail(agenceId, "AgenceId=" + agenceId);
            this.AgencesEmails = AgencesEmails;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerAgenceEmailFeature = async (agenceId: string, command: FiltrerAgenceEmailCommand) => {
        try {
            const filtre = AgenceEmailStore.filtreAgenceEmailToString(command);
            const AgencesEmails = await agent.AgencesEmail.filtrerAgenceEmail(agenceId, filtre);
            this.AgencesEmails = AgencesEmails;
        } catch (error) {
            console.log(error);
        }
    }

    ajouterAgenceEmailFeature = async (agenceId: string, command: AjouterAgenceEmailCommand) => {
        try {
            const AgenceEmail = await agent.AgencesEmail.ajouterAgenceEmail(agenceId, command);
            this.AgenceEmail = AgenceEmail;
        } catch (error) {
            console.log(error);
        }
    }

    modifierAgenceEmailFeature = async (agenceId: string, command: ModifierAgenceEmailCommand) => {

        try {
            const AgenceEmail = await agent.AgencesEmail.modifierAgenceEmail(agenceId, command);
            this.AgenceEmail = AgenceEmail;
        } catch (error) {
            console.log(error);
        }
    }

    supprimerAgenceEmailFeature = async (agenceId: string, id: string) => {
        try {
            const AgenceEmail = await agent.AgencesEmail.supprimerAgenceEmail(agenceId, id);
            this.AgenceEmail = AgenceEmail;
        } catch (error) {
            console.log(error);
        }
    }

    restaurerAgenceEmailFeature = async (agenceId: string, id: string) => {
        try {
            const AgenceEmail = await agent.AgencesEmail.restaurerAgenceEmail(agenceId, id);
            this.AgenceEmail = AgenceEmail;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerAgencesEmailsFeature = async (command: FiltrerAgenceEmailCommand) => {
        try {
            const filtre = AgenceEmailStore.filtreAgenceEmailToString(command);
            const AgencesEmails = await agent.AgencesEmail.filtrerAgencesEmails(filtre);
            this.AgencesEmails = AgencesEmails;
        } catch (error) {
            console.log(error);
        }
    }

    static filtreAgenceEmailToString = (command: FiltrerAgenceEmailCommand) => {
        let filtre = "";
        filtre += (command.agenceId != undefined ? ("AgenceId=" + command.agenceId + "&") : "");
        filtre += (command.adresseMail != undefined ? ("AdresseMail=" + command.adresseMail + "&") : "");
        filtre += (command.inclureSupprime != undefined ? ("InclureSupprime=" + command.inclureSupprime + "&") : "");

        return filtre;
    }
}
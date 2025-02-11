import { makeAutoObservable } from "mobx";
import agent from "../api/agent";
import { AgenceTelephone, AjouterAgenceTelephoneCommand, ModifierAgenceTelephoneCommand } from "../models/courtiers/agences/AgenceTelephone";

export default class AgenceTelephoneStore {
    AgenceTelephone: AgenceTelephone | undefined;
    AgencesTelephones: AgenceTelephone[] | undefined;

    constructor() {
        makeAutoObservable(this)
    }

    recupererAgenceTelephoneFeature = async (agenceId: string, id: string) => {
        try {
            const AgenceTelephone = await agent.AgencesTelephone.recupererAgenceTelephone(agenceId, id);
            this.AgenceTelephone = AgenceTelephone;
        } catch (error) {
            console.log(error);
        }
    }

    listerAgenceTelephonesFeature = async (agenceId: string) => {
        try {
            const AgencesTelephones = await agent.AgencesTelephone.filtrerAgenceTelephone(agenceId, "AgenceId=" + agenceId);
            this.AgencesTelephones = AgencesTelephones;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerAgenceTelephoneFeature = async (agenceId: string, filtre: string) => {
        try {
            const AgencesTelephones = await agent.AgencesTelephone.filtrerAgenceTelephone(agenceId, filtre);
            this.AgencesTelephones = AgencesTelephones;
        } catch (error) {
            console.log(error);
        }
    }

    ajouterAgenceTelephoneFeature = async (agenceId: string, command: AjouterAgenceTelephoneCommand) => {
        try {
            const AgenceTelephone = await agent.AgencesTelephone.ajouterAgenceTelephone(agenceId, command);
            this.AgenceTelephone = AgenceTelephone;
        } catch (error) {
            console.log(error);
        }
    }

    modifierAgenceTelephoneFeature = async (agenceId: string, command: ModifierAgenceTelephoneCommand) => {

        try {
            const AgenceTelephone = await agent.AgencesTelephone.modifierAgenceTelephone(agenceId, command);
            this.AgenceTelephone = AgenceTelephone;
        } catch (error) {
            console.log(error);
        }
    }

    supprimerAgenceTelephoneFeature = async (agenceId: string, id: string) => {
        try {
            const AgenceTelephone = await agent.AgencesTelephone.supprimerAgenceTelephone(agenceId, id);
            this.AgenceTelephone = AgenceTelephone;
        } catch (error) {
            console.log(error);
        }
    }

    restaurerAgenceTelephoneFeature = async (agenceId: string, id: string) => {
        try {
            const AgenceTelephone = await agent.AgencesTelephone.restaurerAgenceTelephone(agenceId, id);
            this.AgenceTelephone = AgenceTelephone;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerAgencesTelephonesFeature = async (filtre: string) => {
        try {
            const AgencesTelephones = await agent.AgencesTelephone.filtrerAgencesTelephones(filtre);
            this.AgencesTelephones = AgencesTelephones;
        } catch (error) {
            console.log(error);
        }
    }
}
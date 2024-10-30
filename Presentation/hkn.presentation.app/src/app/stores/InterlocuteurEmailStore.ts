import { makeAutoObservable } from "mobx";
import agent from "../api/agent";
import { InterlocuteurEmail, AjouterInterlocuteurEmailCommand, ModifierInterlocuteurEmailCommand } from "../models/courtiers/interlocuteurs/InterlocuteurEmail";

export default class InterlocuteurEmailStore {
    InterlocuteurEmail: InterlocuteurEmail | undefined;
    InterlocuteursEmail: InterlocuteurEmail[] | undefined;

    constructor() {
        makeAutoObservable(this)
    }

    recupererInterlocuteurEmailFeature = async (interlocuteurId: string, id: string) => {
        try {
            const InterlocuteurEmail = await agent.InterlocuteursEmail.recupererInterlocuteurEmail(interlocuteurId, id);
            this.InterlocuteurEmail = InterlocuteurEmail;
        } catch (error) {
            console.log(error);
        }
    }

    ajouterInterlocuteurEmailFeature = async (interlocuteurId: string, command: AjouterInterlocuteurEmailCommand) => {
        try {
            const InterlocuteurEmail = await agent.InterlocuteursEmail.ajouterInterlocuteurEmail(interlocuteurId, command);
            this.InterlocuteurEmail = InterlocuteurEmail;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerInterlocuteurEmailFeature = async (interlocuteurId: string, filtre: string) => {
        try {
            const InterlocuteursEmail = await agent.InterlocuteursEmail.filtrerInterlocuteurEmail(interlocuteurId, filtre);
            this.InterlocuteursEmail = InterlocuteursEmail;
        } catch (error) {
            console.log(error);
        }
    }

    modifierInterlocuteurEmailFeature = async (interlocuteurId: string, command: ModifierInterlocuteurEmailCommand) => {

        try {
            const InterlocuteurEmail = await agent.InterlocuteursEmail.modifierInterlocuteurEmail(interlocuteurId, command);
            this.InterlocuteurEmail = InterlocuteurEmail;
        } catch (error) {
            console.log(error);
        }
    }

    supprimerInterlocuteurEmailFeature = async (interlocuteurId: string, id: string) => {
        try {
            const InterlocuteurEmail = await agent.InterlocuteursEmail.supprimerInterlocuteurEmail(interlocuteurId, id);
            this.InterlocuteurEmail = InterlocuteurEmail;
        } catch (error) {
            console.log(error);
        }
    }

    restaurerInterlocuteurEmailFeature = async (interlocuteurId: string, id: string) => {
        try {
            const InterlocuteurEmail = await agent.InterlocuteursEmail.restaurerInterlocuteurEmail(interlocuteurId, id);
            this.InterlocuteurEmail = InterlocuteurEmail;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerInterlocuteursEmailFeature = async (filtre: string) => {
        try {
            const InterlocuteursEmail = await agent.InterlocuteursEmail.filtrerInterlocuteursEmail(filtre);
            this.InterlocuteursEmail = InterlocuteursEmail;
        } catch (error) {
            console.log(error);
        }
    }
}
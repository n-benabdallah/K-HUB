import { makeAutoObservable } from "mobx";
import agent from "../api/agent";
import { InterlocuteurTelephone, AjouterInterlocuteurTelephoneCommand, ModifierInterlocuteurTelephoneCommand } from "../models/courtiers/interlocuteurs/InterlocuteurTelephone";

export default class InterlocuteurTelephoneStore {
    InterlocuteurTelephone: InterlocuteurTelephone | undefined;
    InterlocuteursTelephone: InterlocuteurTelephone[] | undefined;

    constructor() {
        makeAutoObservable(this)
    }

    recupererInterlocuteurTelephoneFeature = async (agenceId: string, interlocuteurId: string, id: string) => {
        try {
            const InterlocuteurTelephone = await agent.InterlocuteursTelephone.recupererInterlocuteurTelephone(agenceId, interlocuteurId, id);
            this.InterlocuteurTelephone = InterlocuteurTelephone;
        } catch (error) {
            console.log(error);
        }
    }

    ajouterInterlocuteurTelephoneFeature = async (agenceId: string, interlocuteurId: string, command: AjouterInterlocuteurTelephoneCommand) => {
        try {
            const InterlocuteurTelephone = await agent.InterlocuteursTelephone.ajouterInterlocuteurTelephone(agenceId, interlocuteurId, command);
            this.InterlocuteurTelephone = InterlocuteurTelephone;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerInterlocuteurTelephoneFeature = async (agenceId: string, interlocuteurId: string, filtre: string) => {
        try {
            const InterlocuteursTelephone = await agent.InterlocuteursTelephone.filtrerInterlocuteurTelephone(agenceId, interlocuteurId, filtre);
            this.InterlocuteursTelephone = InterlocuteursTelephone;
        } catch (error) {
            console.log(error);
        }
    }

    modifierInterlocuteurTelephoneFeature = async (agenceId: string, interlocuteurId: string, command: ModifierInterlocuteurTelephoneCommand) => {

        try {
            const InterlocuteurTelephone = await agent.InterlocuteursTelephone.modifierInterlocuteurTelephone(agenceId, interlocuteurId, command);
            this.InterlocuteurTelephone = InterlocuteurTelephone;
        } catch (error) {
            console.log(error);
        }
    }

    supprimerInterlocuteurTelephoneFeature = async (agenceId: string, interlocuteurId: string, id: string) => {
        try {
            const InterlocuteurTelephone = await agent.InterlocuteursTelephone.supprimerInterlocuteurTelephone(agenceId, interlocuteurId, id);
            this.InterlocuteurTelephone = InterlocuteurTelephone;
        } catch (error) {
            console.log(error);
        }
    }

    restaurerInterlocuteurTelephoneFeature = async (agenceId: string, interlocuteurId: string, id: string) => {
        try {
            const InterlocuteurTelephone = await agent.InterlocuteursTelephone.restaurerInterlocuteurTelephone(agenceId, interlocuteurId, id);
            this.InterlocuteurTelephone = InterlocuteurTelephone;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerInterlocuteursTelephoneFeature = async (filtre: string) => {
        try {
            const InterlocuteursTelephone = await agent.InterlocuteursTelephone.filtrerInterlocuteursTelephone(filtre);
            this.InterlocuteursTelephone = InterlocuteursTelephone;
        } catch (error) {
            console.log(error);
        }
    }
}
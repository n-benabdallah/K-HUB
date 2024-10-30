import { makeAutoObservable } from "mobx";
import agent from "../api/agent";
import { InterlocuteurTelephone, AjouterInterlocuteurTelephoneCommand, ModifierInterlocuteurTelephoneCommand } from "../models/courtiers/interlocuteurs/InterlocuteurTelephone";

export default class InterlocuteurTelephoneStore {
    InterlocuteurTelephone: InterlocuteurTelephone | undefined;
    InterlocuteursTelephone: InterlocuteurTelephone[] | undefined;

    constructor() {
        makeAutoObservable(this)
    }

    recupererInterlocuteurTelephoneFeature = async (interlocuteurId: string, id: string) => {
        try {
            const InterlocuteurTelephone = await agent.InterlocuteursTelephone.recupererInterlocuteurTelephone(interlocuteurId, id);
            this.InterlocuteurTelephone = InterlocuteurTelephone;
        } catch (error) {
            console.log(error);
        }
    }

    ajouterInterlocuteurTelephoneFeature = async (interlocuteurId: string, command: AjouterInterlocuteurTelephoneCommand) => {
        try {
            const InterlocuteurTelephone = await agent.InterlocuteursTelephone.ajouterInterlocuteurTelephone(interlocuteurId, command);
            this.InterlocuteurTelephone = InterlocuteurTelephone;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerInterlocuteurTelephoneFeature = async (interlocuteurId: string, filtre: string) => {
        try {
            const InterlocuteursTelephone = await agent.InterlocuteursTelephone.filtrerInterlocuteurTelephone(interlocuteurId, filtre);
            this.InterlocuteursTelephone = InterlocuteursTelephone;
        } catch (error) {
            console.log(error);
        }
    }

    modifierInterlocuteurTelephoneFeature = async (interlocuteurId: string, command: ModifierInterlocuteurTelephoneCommand) => {

        try {
            const InterlocuteurTelephone = await agent.InterlocuteursTelephone.modifierInterlocuteurTelephone(interlocuteurId, command);
            this.InterlocuteurTelephone = InterlocuteurTelephone;
        } catch (error) {
            console.log(error);
        }
    }

    supprimerInterlocuteurTelephoneFeature = async (interlocuteurId: string, id: string) => {
        try {
            const InterlocuteurTelephone = await agent.InterlocuteursTelephone.supprimerInterlocuteurTelephone(interlocuteurId, id);
            this.InterlocuteurTelephone = InterlocuteurTelephone;
        } catch (error) {
            console.log(error);
        }
    }

    restaurerInterlocuteurTelephoneFeature = async (interlocuteurId: string, id: string) => {
        try {
            const InterlocuteurTelephone = await agent.InterlocuteursTelephone.restaurerInterlocuteurTelephone(interlocuteurId, id);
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
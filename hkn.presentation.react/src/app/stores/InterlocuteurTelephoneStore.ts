import { makeAutoObservable } from "mobx";
import agent from "../api/agent";
import { AjouterInterlocuteurTelephoneCommand, FiltrerInterlocuteurTelephoneCommand, InterlocuteurTelephone, ModifierInterlocuteurTelephoneCommand } from "../models/courtiers/interlocuteurs/InterlocuteurTelephone";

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

    filtrerInterlocuteurTelephoneFeature = async (agenceId: string, interlocuteurId: string, command: FiltrerInterlocuteurTelephoneCommand) => {
        try {
            let filtre = "";
            filtre += (command.interlocuteurId != undefined ? ("InterlocuteurId=" + command.interlocuteurId + "&") : "");
            filtre += (command.libelle != undefined ? ("Libelle=" + command.libelle + "&") : "");
            filtre += (command.numeroTelephone != undefined ? ("NumeroTelephone=" + command.numeroTelephone + "&") : "");
            filtre += (command.fonction != undefined ? ("Fonction=" + command.fonction + "&") : "");
            filtre += (command.creationDate != undefined ? ("CreationDate=" + command.creationDate + "&") : "");
            filtre += (command.modificationDate != undefined ? ("ModificationDate=" + command.modificationDate + "&") : "");
            filtre += (command.suppressionDate != undefined ? ("SuppressionDate=" + command.suppressionDate + "&") : "");
            filtre += (command.estSupprime != undefined ? ("EstSupprime=" + command.estSupprime + "&") : "");
            filtre += (command.suppressionToken != undefined ? ("SuppressionToken=" + command.suppressionToken + "&") : "");
            filtre += (command.creationUserId != undefined ? ("CreationUserId=" + command.creationUserId + "&") : "");
            filtre += (command.modificationUserId != undefined ? ("ModificationUserId=" + command.modificationUserId + "&") : "");
            filtre += (command.suppressionUserId != undefined ? ("SuppressionUserId=" + command.suppressionUserId + "&") : "");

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

    filtrerInterlocuteursTelephoneFeature = async (command: FiltrerInterlocuteurTelephoneCommand) => {
        try {
            let filtre = "";
            filtre += (command.interlocuteurId != undefined ? ("InterlocuteurId=" + command.interlocuteurId + "&") : "");
            filtre += (command.libelle != undefined ? ("Libelle=" + command.libelle + "&") : "");
            filtre += (command.numeroTelephone != undefined ? ("NumeroTelephone=" + command.numeroTelephone + "&") : "");
            filtre += (command.fonction != undefined ? ("Fonction=" + command.fonction + "&") : "");
            filtre += (command.creationDate != undefined ? ("CreationDate=" + command.creationDate + "&") : "");
            filtre += (command.modificationDate != undefined ? ("ModificationDate=" + command.modificationDate + "&") : "");
            filtre += (command.suppressionDate != undefined ? ("SuppressionDate=" + command.suppressionDate + "&") : "");
            filtre += (command.estSupprime != undefined ? ("EstSupprime=" + command.estSupprime + "&") : "");
            filtre += (command.suppressionToken != undefined ? ("SuppressionToken=" + command.suppressionToken + "&") : "");
            filtre += (command.creationUserId != undefined ? ("CreationUserId=" + command.creationUserId + "&") : "");
            filtre += (command.modificationUserId != undefined ? ("ModificationUserId=" + command.modificationUserId + "&") : "");
            filtre += (command.suppressionUserId != undefined ? ("SuppressionUserId=" + command.suppressionUserId + "&") : "");

            const InterlocuteursTelephone = await agent.InterlocuteursTelephone.filtrerInterlocuteursTelephone(filtre);
            this.InterlocuteursTelephone = InterlocuteursTelephone;
        } catch (error) {
            console.log(error);
        }
    }
}
import { makeAutoObservable } from "mobx";
import agent from "../api/agent";
import { AjouterInterlocuteurEmailCommand, FiltrerInterlocuteurEmailCommand, InterlocuteurEmail, ModifierInterlocuteurEmailCommand } from "../models/courtiers/interlocuteurs/InterlocuteurEmail";

export default class InterlocuteurEmailStore {
    InterlocuteurEmail: InterlocuteurEmail | undefined;
    InterlocuteursEmail: InterlocuteurEmail[] | undefined;

    constructor() {
        makeAutoObservable(this)
    }

    recupererInterlocuteurEmailFeature = async (agenceId: string, interlocuteurId: string, id: string) => {
        try {
            const InterlocuteurEmail = await agent.InterlocuteursEmail.recupererInterlocuteurEmail(agenceId, interlocuteurId, id);
            this.InterlocuteurEmail = InterlocuteurEmail;
        } catch (error) {
            console.log(error);
        }
    }

    ajouterInterlocuteurEmailFeature = async (agenceId: string, interlocuteurId: string, command: AjouterInterlocuteurEmailCommand) => {
        try {
            const InterlocuteurEmail = await agent.InterlocuteursEmail.ajouterInterlocuteurEmail(agenceId, interlocuteurId, command);
            this.InterlocuteurEmail = InterlocuteurEmail;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerInterlocuteurEmailFeature = async (agenceId: string, interlocuteurId: string, command: FiltrerInterlocuteurEmailCommand) => {
        try { 
            let filtre = "";
            filtre += (command.interlocuteurId != undefined ? ("InterlocuteurId=" + command.interlocuteurId + "&") : "");
            filtre += (command.libelle != undefined ? ("Libelle=" + command.libelle + "&") : "");
            filtre += (command.adresseMail != undefined ? ("AdresseMail=" + command.adresseMail + "&") : "");
            filtre += (command.fonction != undefined ? ("Fonction=" + command.fonction + "&") : "");
            filtre += (command.creationDate != undefined ? ("CreationDate=" + command.creationDate + "&") : "");
            filtre += (command.modificationDate != undefined ? ("ModificationDate=" + command.modificationDate + "&") : "");
            filtre += (command.suppressionDate != undefined ? ("SuppressionDate=" + command.suppressionDate + "&") : "");
            filtre += (command.estSupprime != undefined ? ("EstSupprime=" + command.estSupprime + "&") : "");
            filtre += (command.suppressionToken != undefined ? ("SuppressionToken=" + command.suppressionToken + "&") : "");
            filtre += (command.creationUserId != undefined ? ("CreationUserId=" + command.creationUserId + "&") : "");
            filtre += (command.modificationUserId != undefined ? ("ModificationUserId=" + command.modificationUserId + "&") : "");
            filtre += (command.suppressionUserId != undefined ? ("SuppressionUserId=" + command.suppressionUserId + "&") : "");

            const InterlocuteursEmail = await agent.InterlocuteursEmail.filtrerInterlocuteurEmail(agenceId, interlocuteurId, filtre);
            this.InterlocuteursEmail = InterlocuteursEmail;
        } catch (error) {
            console.log(error);
        }
    }

    modifierInterlocuteurEmailFeature = async (agenceId: string, interlocuteurId: string, command: ModifierInterlocuteurEmailCommand) => {

        try {
            const InterlocuteurEmail = await agent.InterlocuteursEmail.modifierInterlocuteurEmail(agenceId, interlocuteurId, command);
            this.InterlocuteurEmail = InterlocuteurEmail;
        } catch (error) {
            console.log(error);
        }
    }

    supprimerInterlocuteurEmailFeature = async (agenceId: string, interlocuteurId: string, id: string) => {
        try {
            const InterlocuteurEmail = await agent.InterlocuteursEmail.supprimerInterlocuteurEmail(agenceId, interlocuteurId, id);
            this.InterlocuteurEmail = InterlocuteurEmail;
        } catch (error) {
            console.log(error);
        }
    }

    restaurerInterlocuteurEmailFeature = async (agenceId: string, interlocuteurId: string, id: string) => {
        try {
            const InterlocuteurEmail = await agent.InterlocuteursEmail.restaurerInterlocuteurEmail(agenceId, interlocuteurId, id);
            this.InterlocuteurEmail = InterlocuteurEmail;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerInterlocuteursEmailFeature = async (command: FiltrerInterlocuteurEmailCommand) => {
        try {
            let filtre = "";
            filtre += (command.interlocuteurId != undefined ? ("InterlocuteurId=" + command.interlocuteurId + "&") : "");
            filtre += (command.libelle != undefined ? ("Libelle=" + command.libelle + "&") : "");
            filtre += (command.adresseMail != undefined ? ("AdresseMail=" + command.adresseMail + "&") : "");
            filtre += (command.fonction != undefined ? ("Fonction=" + command.fonction + "&") : "");
            filtre += (command.creationDate != undefined ? ("CreationDate=" + command.creationDate + "&") : "");
            filtre += (command.modificationDate != undefined ? ("ModificationDate=" + command.modificationDate + "&") : "");
            filtre += (command.suppressionDate != undefined ? ("SuppressionDate=" + command.suppressionDate + "&") : "");
            filtre += (command.estSupprime != undefined ? ("EstSupprime=" + command.estSupprime + "&") : "");
            filtre += (command.suppressionToken != undefined ? ("SuppressionToken=" + command.suppressionToken + "&") : "");
            filtre += (command.creationUserId != undefined ? ("CreationUserId=" + command.creationUserId + "&") : "");
            filtre += (command.modificationUserId != undefined ? ("ModificationUserId=" + command.modificationUserId + "&") : "");
            filtre += (command.suppressionUserId != undefined ? ("SuppressionUserId=" + command.suppressionUserId + "&") : "");

            const InterlocuteursEmail = await agent.InterlocuteursEmail.filtrerInterlocuteursEmail(filtre);
            this.InterlocuteursEmail = InterlocuteursEmail;
        } catch (error) {
            console.log(error);
        }
    }
}
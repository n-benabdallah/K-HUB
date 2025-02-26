import { makeAutoObservable } from "mobx";
import agent from "../api/agent";
import { AjouterInterlocuteurCommand, EchangerRepresentantLegalCommand, FiltrerInterlocuteurCommand, Interlocuteur, ModifierInterlocuteurCommand } from "../models/courtiers/interlocuteurs/Interlocuteur";
import InterlocuteurEmailStore from "./InterlocuteurEmailStore";
import InterlocuteurTelephoneStore from "./InterlocuteurTelephoneStore";

export default class InterlocuteurStore {
    Interlocuteur: Interlocuteur | undefined;
    Interlocuteurs: Interlocuteur[] | undefined;

    constructor() {
        makeAutoObservable(this)
    }

    recupererInterlocuteurFeature = async (agenceId: string, id: string) => {
        try {
            const Interlocuteur = await agent.Interlocuteurs.recupererInterlocuteur(agenceId, id);
            this.Interlocuteur = Interlocuteur;
            this.Interlocuteur.nomPrenom = Interlocuteur.nom + " " + Interlocuteur.prenom;
        } catch (error) {
            console.log(error);
        }
    }

    ajouterInterlocuteurFeature = async (agenceId: string, command: AjouterInterlocuteurCommand) => {
        try {
            const Interlocuteur = await agent.Interlocuteurs.ajouterInterlocuteur(agenceId, command);
            this.Interlocuteur = Interlocuteur;
        } catch (error) {
            console.log(error);
        }
    }

    modifierInterlocuteurFeature = async (agenceId: string, command: ModifierInterlocuteurCommand) => {

        try {
            const Interlocuteur = await agent.Interlocuteurs.modifierInterlocuteur(agenceId, command);
            this.Interlocuteur = Interlocuteur;
        } catch (error) {
            console.log(error);
        }
    }

    echangerRepresentantLegalFeature = async (agenceId: string, command: EchangerRepresentantLegalCommand) => {

        try {
            const Interlocuteur = await agent.Interlocuteurs.echangerRepresentantLegal(agenceId, command);
            this.Interlocuteur = Interlocuteur;
        } catch (error) {
            console.log(error);
        }
    }

    supprimerInterlocuteurFeature = async (agenceId: string, id: string) => {
        try {
            const Interlocuteur = await agent.Interlocuteurs.supprimerInterlocuteur(agenceId, id);
            this.Interlocuteur = Interlocuteur;
        } catch (error) {
            console.log(error);
        }
    }

    restaurerInterlocuteurFeature = async (agenceId: string, id: string) => {
        try {
            const Interlocuteur = await agent.Interlocuteurs.restaurerInterlocuteur(agenceId, id);
            this.Interlocuteur = Interlocuteur;
        } catch (error) {
            console.log(error);
        }
    }
    
    desactiverInterlocuteurFeature = async (agenceId: string, id: string) => {
        try {
            const Interlocuteur = await agent.Interlocuteurs.desactiverInterlocuteur(agenceId, id);
            this.Interlocuteur = Interlocuteur;
        } catch (error) {
            console.log(error);
        }
    }

    reactiverInterlocuteurFeature = async (agenceId: string, id: string) => {
        try {
            const Interlocuteur = await agent.Interlocuteurs.reactiverInterlocuteur(agenceId, id);
            this.Interlocuteur = Interlocuteur;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerInterlocuteursFeature = async (command: FiltrerInterlocuteurCommand) => {
        try {
            const filtre = InterlocuteurStore.filtreInterlocuteurToString(command);
            const Interlocuteurs = await agent.Interlocuteurs.filtrerInterlocuteurs(filtre);
            this.Interlocuteurs = Interlocuteurs;
            this.Interlocuteurs.map(interlocuteur => interlocuteur.nomPrenom = interlocuteur.nom + " " + interlocuteur.prenom);
        } catch (error) {
            console.log(error);
        }
    }

    static filtreInterlocuteurToString = (command: FiltrerInterlocuteurCommand) => {
        let filtre = "";
        filtre += (command.id != undefined ? ("Id=" + command.id + "&") : "");
        filtre += (command.agenceId != undefined ? ("AgenceId=" + command.agenceId + "&") : "");
        filtre += (command.nom != undefined ? ("Nom=" + command.nom + "&") : "");
        filtre += (command.prenom != undefined ? ("Prenom=" + command.prenom + "&") : "");
        filtre += (command.civilite != undefined ? ("Civilite=" + command.civilite + "&") : "");
        filtre += (command.role != undefined ? ("Role=" + command.role + "&") : "");
        filtre += (command.statut != undefined ? ("Statut=" + command.statut + "&") : "");
        filtre += (command.creationDate != undefined ? ("CreationDate=" + command.creationDate + "&") : "");
        filtre += (command.inclureSupprime != undefined ? ("InclureSupprime=" + command.inclureSupprime + "&") : "");
        filtre += (command.emailFiltre != undefined ? InterlocuteurEmailStore.filtreInterlocuteurEmailToString(command.emailFiltre) : "");
        filtre += (command.telephoneFiltre != undefined ? InterlocuteurTelephoneStore.filtreInterlocuteurTelephoneToString(command.telephoneFiltre) : "");

        return filtre;
    }
}
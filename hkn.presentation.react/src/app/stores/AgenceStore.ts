import { makeAutoObservable } from "mobx";
import agent from "../api/agent";
import { Agence, AjouterAgenceCommand, FiltrerAgenceCommand, ModifierAgenceCommand } from "../models/courtiers/agences/Agence";
import { AgenceMomentCle, FiltrerAgenceMomentCleCommand } from "../models/courtiers/agences/AgenceMomentCle";
import { AgenceTypeEnum } from "../models/courtiers/agences/AgenceTypeEnum";
import { Groupement } from "../models/courtiers/groupements/Groupement";
import { FiltrerInterlocuteurCommand, Interlocuteur } from "../models/courtiers/interlocuteurs/Interlocuteur";
import AgenceCoordonneesBancairesStore from "./AgenceCoordonneesBancairesStore";
import AgenceCoordonneesPostalesStore from "./AgenceCoordonneesPostalesStore";
import AgenceEmailStore from "./AgenceEmailStore";
import AgenceTelephoneStore from "./AgenceTelephoneStore";
import InterlocuteurStore from "./InterlocuteurStore";

export default class AgenceStore {
    Agence: Agence | undefined;
    Agences: Agence[] | undefined;
    AgenceInterlocuteurs: Interlocuteur[] | undefined;
    AgenceGroupements: Groupement[] | undefined;
    AgenceMomentsCles: AgenceMomentCle[] | undefined;

    constructor() {
        makeAutoObservable(this)
    }

    recupererAgenceFeature = async (id: string) => {
        try {
            const Agence = await agent.Agences.recupererAgence(id);
            this.Agence = Agence;
            if (Agence.type == AgenceTypeEnum.Agent)
                this.recupererCompagnieFeature(id, Agence.compagnieId);
        } catch (error) {
            console.log(error);
        }
    }

    listerAgencesFeature = async () => {
        try {
            const Agences = await agent.Agences.filtrerAgences("");
            this.Agences = Agences;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerAgencesFeature = async (command: FiltrerAgenceCommand) => {
        try {
            const filtre = this.filtreAgenceToString(command);
            const Agences = await agent.Agences.filtrerAgences(filtre);
            this.Agences = Agences;
        } catch (error) {
            console.log(error);
        }
    }

    ajouterAgenceFeature = async (command: AjouterAgenceCommand) => {
        try {
            const Agence = await agent.Agences.ajouterAgence(command);
            //router.navigate(`/Agences/${Agence.id}`);
            this.Agence = Agence;
        } catch (error) {
            console.log(error);
        }
    }

    modifierAgenceFeature = async (command: ModifierAgenceCommand) => {

        try {
            const Agence = await agent.Agences.modifierAgence(command);
            //router.navigate(`/Agences/${Agence.id}`);
            this.Agence = Agence;
        } catch (error) {
            console.log(error);
        }
    }

    supprimerAgenceFeature = async (id: string) => {
        try {
            const Agence = await agent.Agences.supprimerAgence(id);
            this.Agence = Agence;
        } catch (error) {
            console.log(error);
        }
    }

    restaurerAgenceFeature = async (id: string) => {
        try {
            const Agence = await agent.Agences.restaurerAgence(id);
            this.Agence = Agence;
        } catch (error) {
            console.log(error);
        }
    }

    suspendreAgenceFeature = async (id: string) => {
        try {
            const Agence = await agent.Agences.suspendreAgence(id);
            this.Agence = Agence;
        } catch (error) {
            console.log(error);
        }
    }

    fermerAgenceFeature = async (id: string) => {
        try {
            const Agence = await agent.Agences.fermerAgence(id);
            this.Agence = Agence;
        } catch (error) {
            console.log(error);
        }
    }

    radierAgenceFeature = async (id: string) => {
        try {
            const Agence = await agent.Agences.radierAgence(id);
            this.Agence = Agence;
        } catch (error) {
            console.log(error);
        }
    }

    activerAgenceFeature = async (id: string) => {
        try {
            const Agence = await agent.Agences.activerAgence(id);
            this.Agence = Agence;
        } catch (error) {
            console.log(error);
        }
    }

    ajouterGroupementsAgenceFeature = async (id: string, groupementsIds: string[]) => {
        try {
            const Agence = await agent.Agences.ajouterGroupementsAgence(id, groupementsIds);
            this.Agence = Agence;
        } catch (error) {
            console.log(error);
        }
    }

    retirerGroupementsAgenceFeature = async (id: string, groupementsIds: string[]) => {
        try {
            const Agence = await agent.Agences.retirerGroupementsAgence(id, groupementsIds);
            this.Agence = Agence;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerGroupementsAgenceFeature = async (id: string, filtre: string) => {
        try {
            const AgenceGroupements = await agent.Agences.filtrerGroupementsAgence(id, filtre);
            this.AgenceGroupements = AgenceGroupements;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerAgenceInterlocuteursFeature = async (id: string, command: FiltrerInterlocuteurCommand) => {
        try {
            const filtre = InterlocuteurStore.filtreInterlocuteurToString(command);
            const AgenceInterlocuteurs = await agent.Agences.filtrerAgenceInterlocuteurs(id, filtre);
            this.AgenceInterlocuteurs = AgenceInterlocuteurs;
            this.AgenceInterlocuteurs.map(interlocuteur => interlocuteur.nomPrenom = interlocuteur.nom + " " + interlocuteur.prenom);
        } catch (error) {
            console.log(error);
        }
    }

    recupererCompagnieFeature = async (id: string, compagnieId: string) => {
        try {
            const AgenceCompagnie = await agent.Agences.recupererCompagnie(id, compagnieId);
            if (this.Agence != undefined)
                this.Agence.compagnie = AgenceCompagnie;
        } catch (error) {
            console.log(error);
        }
    }

    ajouterCompagnieFeature = async (id: string, compagnieId: string) => {
        try {
            const Agence = await agent.Agences.ajouterCompagnie(id, compagnieId);
            this.Agence = Agence;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerAgencesMomentsClesFeature = async (command: FiltrerAgenceMomentCleCommand) => {
        try {
            const filtre = this.filtreAgenceMomentCleToString(command);
            const AgencesMomentsCles = await agent.AgencesMomentCle.filtrerAgencesMomentsCles(filtre);
            this.AgenceMomentsCles = AgencesMomentsCles;
        } catch (error) {
            console.log(error);
        }
    }

    supprimerAgenceMomentCleFeature = async(agenceId: string, id: string) => {
        try {
            const AgenceMomentCle = await agent.AgencesMomentCle.supprimerAgenceMomentCle(agenceId, id);
            //this. = AgenceMomentCle;
        } catch (error) {
            console.log(error);
        }
    }

    filtreAgenceToString = (command: FiltrerAgenceCommand) => {
        let filtre = "";
        filtre += (command.groupementId != undefined ? ("GroupementId=" + command.groupementId + "&") : "");
        filtre += (command.type != undefined ? ("Type=" + command.type + "&") : "");
        filtre += (command.nomCommercial != undefined ? ("NomCommercial=" + command.nomCommercial + "&") : "");
        filtre += (command.orias != undefined ? ("Orias=" + command.orias + "&") : "");
        filtre += (command.siren != undefined ? ("Siren=" + command.siren + "&") : "");
        filtre += (command.compagnieId != undefined ? ("CompagnieId=" + command.compagnieId + "&") : "");
        filtre += (command.statut != undefined ? ("Statut=" + command.statut + "&") : "");
        filtre += (command.capitalSocial != undefined ? ("CapitalSocial=" + command.capitalSocial + "&") : "");
        filtre += (command.rcs != undefined ? ("Rcs=" + command.rcs + "&") : "");
        filtre += (command.inclureSupprime != undefined ? ("InclureSupprime=" + command.inclureSupprime + "&") : "");
        // filtre compagnie
        filtre += (command.emailFiltre != undefined ? AgenceEmailStore.filtreAgenceEmailToString(command.emailFiltre) : "");
        filtre += (command.telephoneFiltre != undefined ? AgenceTelephoneStore.filtreAgenceTelephoneToString(command.telephoneFiltre) : "");
        filtre += (command.coordonneesBancairesFiltre != undefined ? AgenceCoordonneesBancairesStore.filtreAgenceCoordonneesBancairesToString(command.coordonneesBancairesFiltre) : "");
        filtre += (command.coordonneesPostalesFiltre != undefined ? AgenceCoordonneesPostalesStore.filtreAgenceCoordonneesPostalesToString(command.coordonneesPostalesFiltre) : "");
        filtre += (command.momentCleFiltre != undefined ? this.filtreAgenceMomentCleToString(command.momentCleFiltre) : "");
        filtre += (command.interlocuteurFiltre != undefined ? InterlocuteurStore.filtreInterlocuteurToString(command.interlocuteurFiltre) : "");

        return filtre;
    }

    filtreAgenceMomentCleToString = (command: FiltrerAgenceMomentCleCommand) => {
        let filtre = "";
        filtre += (command.agenceId != undefined ? ("AgenceId=" + command.agenceId + "&") : "");
        filtre += (command.moment != undefined ? ("Moment=" + command.moment + "&") : "");
        filtre += (command.debutDate != undefined ? ("DebutDate=" + command.debutDate + "&") : "");
        filtre += (command.finDate != undefined ? ("FinDate=" + command.finDate + "&") : "");

        return filtre;
    }
}
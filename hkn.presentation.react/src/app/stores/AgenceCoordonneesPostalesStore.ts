import { makeAutoObservable } from "mobx";
import agent from "../api/agent";
import { AgenceCoordonneesPostales, AjouterAgenceCoordonneesPostalesCommand, FiltrerAgenceCoordonneesPostalesCommand, ModifierAgenceCoordonneesPostalesCommand } from "../models/courtiers/agences/AgenceCoordonneesPostales";

export default class AgenceCoordonneesPostalesStore {
    AgenceCoordonneesPostales: AgenceCoordonneesPostales | undefined;
    AgencesCoordonneesPostales: AgenceCoordonneesPostales[] | undefined;

    constructor() {
        makeAutoObservable(this)
    }

    recupererAgenceCoordonneesPostalesFeature = async (agenceId: string, id: string) => {
        try {
            const AgenceCoordonneesPostales = await agent.AgencesCoordonneesPostales.recupererAgenceCoordonneesPostales(agenceId, id);
            this.AgenceCoordonneesPostales = AgenceCoordonneesPostales;
        } catch (error) {
            console.log(error);
        }
    }

    listerAgenceCoordonneesPostalesFeature = async (agenceId: string) => {
        try {
            const AgencesCoordonneesPostales = await agent.AgencesCoordonneesPostales.filtrerAgenceCoordonneesPostales(agenceId, "AgenceId=" + agenceId);
            this.AgencesCoordonneesPostales = AgencesCoordonneesPostales;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerAgenceCoordonneesPostalesFeature = async (agenceId: string, command: FiltrerAgenceCoordonneesPostalesCommand) => {
        try {
            const filtre = AgenceCoordonneesPostalesStore.filtreAgenceCoordonneesPostalesToString(command);
            const AgencesCoordonneesPostales = await agent.AgencesCoordonneesPostales.filtrerAgenceCoordonneesPostales(agenceId, filtre);
            this.AgencesCoordonneesPostales = AgencesCoordonneesPostales;
        } catch (error) {
            console.log(error);
        }
    }

    ajouterAgenceCoordonneesPostalesFeature = async (agenceId: string, command: AjouterAgenceCoordonneesPostalesCommand) => {
        try {
            const AgenceCoordonneesPostales = await agent.AgencesCoordonneesPostales.ajouterAgenceCoordonneesPostales(agenceId, command);
            this.AgenceCoordonneesPostales = AgenceCoordonneesPostales;
        } catch (error) {
            console.log(error);
        }
    }

    modifierAgenceCoordonneesPostalesFeature = async (agenceId: string, command: ModifierAgenceCoordonneesPostalesCommand) => {

        try {
            const AgenceCoordonneesPostales = await agent.AgencesCoordonneesPostales.modifierAgenceCoordonneesPostales(agenceId, command);
            this.AgenceCoordonneesPostales = AgenceCoordonneesPostales;
        } catch (error) {
            console.log(error);
        }
    }

    supprimerAgenceCoordonneesPostalesFeature = async (agenceId: string, id: string) => {
        try {
            const AgenceCoordonneesPostales = await agent.AgencesCoordonneesPostales.supprimerAgenceCoordonneesPostales(agenceId, id);
            this.AgenceCoordonneesPostales = AgenceCoordonneesPostales;
        } catch (error) {
            console.log(error);
        }
    }

    restaurerAgenceCoordonneesPostalesFeature = async (agenceId: string, id: string) => {
        try {
            const AgenceCoordonneesPostales = await agent.AgencesCoordonneesPostales.restaurerAgenceCoordonneesPostales(agenceId, id);
            this.AgenceCoordonneesPostales = AgenceCoordonneesPostales;
        } catch (error) {
            console.log(error);
        }
    }

    desactiverAgenceCoordonneesPostalesFeature = async (agenceId: string, id: string) => {
        try {
            const AgenceCoordonneesPostales = await agent.AgencesCoordonneesPostales.desactiverAgenceCoordonneesPostales(agenceId, id);
            this.AgenceCoordonneesPostales = AgenceCoordonneesPostales;
        } catch (error) {
            console.log(error);
        }
    }

    filtrerAgencesCoordonneesPostalesFeature = async (command: FiltrerAgenceCoordonneesPostalesCommand) => {
        try {
            const filtre = AgenceCoordonneesPostalesStore.filtreAgenceCoordonneesPostalesToString(command);
            const AgencesCoordonneesPostales = await agent.AgencesCoordonneesPostales.filtrerAgencesCoordonneesPostales(filtre);
            this.AgencesCoordonneesPostales = AgencesCoordonneesPostales;
        } catch (error) {
            console.log(error);
        }
    }

    static filtreAgenceCoordonneesPostalesToString = (command: FiltrerAgenceCoordonneesPostalesCommand) => {
        let filtre = "";
        filtre += (command.agenceId != undefined ? ("AgenceId=" + command.agenceId + "&") : "");
        filtre += (command.type != undefined ? ("Type=" + command.type + "&") : "");
        filtre += (command.bis != undefined ? ("Bis=" + command.bis + "&") : "");
        filtre += (command.typeVoie != undefined ? ("TypeVoie=" + command.typeVoie + "&") : "");
        filtre += (command.libelleVoie != undefined ? ("LibelleVoie=" + command.libelleVoie + "&") : "");
        filtre += (command.complementAdresse != undefined ? ("ComplementAdresse=" + command.complementAdresse + "&") : "");
        filtre += (command.codeCommune != undefined ? ("CodeCommune=" + command.codeCommune + "&") : "");
        filtre += (command.codePostal != undefined ? ("CodePostal=" + command.codePostal + "&") : "");
        filtre += (command.libelleCommune != undefined ? ("LibelleCommune=" + command.libelleCommune + "&") : "");
        filtre += (command.cedex != undefined ? ("Cedex=" + command.cedex + "&") : "");
        filtre += (command.codePaysEtranger != undefined ? ("CodePaysEtranger=" + command.codePaysEtranger + "&") : "");
        filtre += (command.adresse != undefined ? ("Adresse=" + command.adresse + "&") : "");
        filtre += (command.latitude != undefined ? ("Latitude=" + command.latitude + "&") : "");
        filtre += (command.longitude != undefined ? ("Longitude=" + command.longitude + "&") : "");
        filtre += (command.inclureSupprime != undefined ? ("InclureSupprime=" + command.inclureSupprime + "&") : "");
        filtre += (command.inclureNonActif != undefined ? ("InclureNonActif=" + command.inclureNonActif + "&") : "");
        filtre += (command.debutDate != undefined ? ("DebutDate=" + command.debutDate + "&") : "");
        filtre += (command.finDate != undefined ? ("FinDate=" + command.finDate + "&") : "");

        return filtre;
    }
}
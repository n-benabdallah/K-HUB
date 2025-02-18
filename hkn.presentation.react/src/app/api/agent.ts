import axios, { AxiosError, AxiosResponse } from "axios";
import { toast } from "react-toastify";
import { PaginatedResult } from "../models/Pagination";
import { Agence, AjouterAgenceCommand, ModifierAgenceCommand } from "../models/courtiers/agences/Agence";
import { AgenceCompagnie } from "../models/courtiers/agences/AgenceCompagnie";
import { AgenceCoordonneesBancaires, AjouterAgenceCoordonneesBancairesCommand, ModifierAgenceCoordonneesBancairesCommand } from "../models/courtiers/agences/AgenceCoordonneesBancaires";
import { AgenceCoordonneesPostales, AjouterAgenceCoordonneesPostalesCommand, ModifierAgenceCoordonneesPostalesCommand } from "../models/courtiers/agences/AgenceCoordonneesPostales";
import { AgenceEmail, AjouterAgenceEmailCommand, ModifierAgenceEmailCommand } from "../models/courtiers/agences/AgenceEmail";
import { AgenceMomentCle } from "../models/courtiers/agences/AgenceMomentCle";
import { AgenceTelephone, AjouterAgenceTelephoneCommand, ModifierAgenceTelephoneCommand } from "../models/courtiers/agences/AgenceTelephone";
import { Groupement } from "../models/courtiers/groupements/Groupement";
import { AjouterInterlocuteurCommand, EchangerRepresentantLegalCommand, Interlocuteur, ModifierInterlocuteurCommand } from "../models/courtiers/interlocuteurs/Interlocuteur";
import { AjouterInterlocuteurEmailCommand, InterlocuteurEmail, ModifierInterlocuteurEmailCommand } from "../models/courtiers/interlocuteurs/InterlocuteurEmail";
import { AjouterInterlocuteurTelephoneCommand, InterlocuteurTelephone, ModifierInterlocuteurTelephoneCommand } from "../models/courtiers/interlocuteurs/InterlocuteurTelephone";
import { LienNote } from "../models/notes/LienNote";
import { CreerNoteCommand, ModifierNoteCommand, Note } from "../models/notes/Note";
import { LienTache } from "../models/taches/LienTache";
import { CreerTacheCommand, ModifierTacheCommand, Tache } from "../models/taches/Tache";
import { store } from "../stores/Store";

const sleep = (delay: number) => {
    return new Promise((resolve) => {
        setTimeout(resolve, delay)
    })
}

axios.defaults.baseURL = 'https://localhost:64729/api';

axios.interceptors.request.use(config => {
    const token = store.CommonStore.token;
    if (token && config.headers) config.headers.Authorization = `Bearer ${token}`;
    return config;
})

axios.interceptors.response.use(async response => {
    if (import.meta.env.DEV) await sleep(1000);
    const pagination = response.headers['pagination'];
    if (pagination) {
        response.data = new PaginatedResult(response.data, JSON.parse(pagination));
        return response as AxiosResponse<PaginatedResult<any>>
    }

    return response;
}, (error: AxiosError) => {
    console.log(error);
    const { data, status, config, headers } = error.response as AxiosResponse;
    switch (status) {
        case 400:
            if (config.method === 'get' && Object.prototype.hasOwnProperty.call(data.errors, 'id')) {
                //router.navigate('/not-found');
            }

            if (data.errors) {
                const modelStateErrors = [];
                for (const key in data.errors) {
                    if (data.errors[key]) {
                        modelStateErrors.push(data.errors[key])
                    }
                }
                throw modelStateErrors.flat();
            } else {
                toast.error(data);
            }
            break;
        case 401:
            if (status === 401 && headers['www-authenticate']?.startsWith('Bearer error="invalid_token"')) {
                //store.userStore.logout();
                toast.error('Session expired - please login again');
            } else {
                toast.error('unauthorized');
            }
            break;
        case 403:
            toast.error('forbidden');
            break;
        case 404:
            //router.navigate('/not-found');
            break;
        case 500:
            store.CommonStore.setServerError(data);
            //router.navigate('/server-error');
            break;
    }
    return Promise.reject(error);
})

const responseBody = <T> (response: AxiosResponse<T>) => response.data;


const request = {
    get: <T>(url: string) => axios.get<T>(url).then(responseBody),
    post: <T>(url: string, body: {}) => axios.post<T>(url, body).then(responseBody),
    put: <T>(url: string, body: {}) => axios.put<T>(url, body).then(responseBody),
    del: <T>(url: string) => axios.delete<T>(url).then(responseBody),
}

// TODO : voir si on peut découper / regrouper le fichier par couche/module

const Notes = {
    listerNotes: (inclureSupprime: boolean) => request.get<LienNote[]>(`/Notes/filtrer-liens?InclureSupprime=${inclureSupprime}`),
    filtrerLiensNotes: (filtre: string) => request.get<LienNote[]>(`/Notes/filtrer-liens?${filtre}`),
    recupererNote: (id: string) => request.get<LienNote>(`/Notes/${id}`),
    creerNote: (command: CreerNoteCommand) => request.post<Note>('/Notes', command),
    modifierNote: (command: ModifierNoteCommand) => request.put<Note>(`/Notes/${command.note?.id}`, command),
    supprimerNote: (id: string) => request.del<Note>(`/Notes/${id}`),
    restaurerNote: (id: string) => request.post<Note>(`/Notes/${id}/restaurer`, id),
    publierNote: (id: string) => request.post<Note>(`/Notes/${id}/publier`, id),
}

const Taches = {
    listerTaches: (inclureSupprime: boolean) => request.get<LienTache[]>(`/Taches/filtrer-liens?InclureSupprime=${inclureSupprime}`),
    filtrerLiensTaches: (filtre: string) => request.get<LienTache[]>(`/Taches/filtrer-liens?${filtre}`),
    recupererTache: (id: string) => request.get<LienTache>(`/Taches/${id}`),
    creerTache: (command: CreerTacheCommand) => request.post<Tache>('/Taches', command),
    modifierTache: (command: ModifierTacheCommand) => request.put<Tache>(`/Taches/${command.tache?.id}`, command),
    supprimerTache: (id: string) => request.del<Tache>(`/Taches/${id}`),
    restaurerTache: (id: string) => request.post<Tache>(`/Taches/${id}/restaurer`, id),
}

const Agences = {
    ajouterAgence: (command: AjouterAgenceCommand) => request.post<Agence>('/Courtiers/agences', command),
    //listerAgences: (inclureSupprime: boolean) => request.get<Agence[]>(`/Courtiers/agences/filtrer-liens?InclureSupprime=${inclureSupprime}`),
    filtrerAgences: (filtre: string) => request.get<Agence[]>(`/Courtiers/agences/filtrer?${filtre}`),
    recupererAgence: (id: string) => request.get<Agence>(`/Courtiers/agences/${id}`),
    supprimerAgence: (id: string) => request.del<Agence>(`/Courtiers/agences/${id}`),
    modifierAgence: (command: ModifierAgenceCommand) => request.put<Agence>(`/Courtiers/agences/${command.agence?.id}`, command),
    restaurerAgence: (id: string) => request.post<Agence>(`/Courtiers/agences/${id}/restaurer`, id),
    suspendreAgence: (id: string) => request.post<Agence>(`/Courtiers/agences/${id}/suspendre`, id),
    fermerAgence: (id: string) => request.post<Agence>(`/Courtiers/agences/${id}/fermer`, id),
    radierAgence: (id: string) => request.post<Agence>(`/Courtiers/agences/${id}/radier`, id),
    activerAgence: (id: string) => request.post<Agence>(`/Courtiers/agences/${id}/activer`, id),
    ajouterGroupementsAgence: (id: string, groupementsIds: string[]) => request.post<Agence>(`/Courtiers/agences/${id}/groupements?${groupementsIds}`, id),
    retirerGroupementsAgence: (id: string, groupementsIds: string[]) => request.del<Agence>(`/Courtiers/agences/${id}/groupements?${groupementsIds}`),
    filtrerGroupementsAgence: (id: string, filtre: string) => request.get<Groupement[]>(`/Courtiers/agences/${id}/groupements?${filtre}`),
    filtrerAgenceInterlocuteurs: (id: string, filtre: string) => request.get<Interlocuteur[]>(`/Courtiers/agences/${id}/interlocuteurs?${filtre}`),
    recupererCompagnie: (id: string, compagnieId: string) => request.get<AgenceCompagnie>(`/Courtiers/agences/${id}/compagnies/${compagnieId}`),
    ajouterCompagnie: (id: string, compagnieId: string) => request.get<Agence>(`/Courtiers/agences/${id}/compagnies/${compagnieId}/ajouter`),
}

const AgencesCoordonneesBancaires = {
    ajouterAgenceCoordonneesBancaires: (agenceId: string, command: AjouterAgenceCoordonneesBancairesCommand) => request.post<AgenceCoordonneesBancaires>(`/Courtiers/agences/${agenceId}/coordonnees-bancaires`, command),
    //listerAgences: (inclureSupprime: boolean) => request.get<Agence[]>(`/Courtiers/agences/filtrer-liens?InclureSupprime=${inclureSupprime}`),
    filtrerAgenceCoordonneesBancaires: (agenceId: string, filtre: string) => request.get<AgenceCoordonneesBancaires[]>(`/Courtiers/agences/${agenceId}/coordonnees-bancaires?${filtre}`),
    recupererAgenceCoordonneesBancaires: (agenceId: string, id: string) => request.get<AgenceCoordonneesBancaires>(`/Courtiers/agences/${agenceId}/coordonnees-bancaires/${id}`),
    supprimerAgenceCoordonneesBancaires: (agenceId: string, id: string) => request.del<AgenceCoordonneesBancaires>(`/Courtiers/agences/${agenceId}/coordonnees-bancaires/${id}`),
    modifierAgenceCoordonneesBancaires: (agenceId: string, command: ModifierAgenceCoordonneesBancairesCommand) => request.put<AgenceCoordonneesBancaires>(`/Courtiers/agences/${agenceId}/coordonnees-bancaires/${command.coordonneesBancaires?.id}`, command),
    restaurerAgenceCoordonneesBancaires: (agenceId: string, id: string) => request.post<AgenceCoordonneesBancaires>(`/Courtiers/agences/${agenceId}/coordonnees-bancaires/${id}/restaurer`, id),
    desactiverAgenceCoordonneesBancaires: (agenceId: string, id: string) => request.post<AgenceCoordonneesBancaires>(`/Courtiers/agences/${agenceId}/coordonnees-bancaires/${id}/desactiver`, id),
    filtrerAgencesCoordonneesBancaires: (filtre: string) => request.get<AgenceCoordonneesBancaires[]>(`/Courtiers/agences/coordonnees-bancaires/filtrer?${filtre}`),
}

const AgencesCoordonneesPostales = {
    ajouterAgenceCoordonneesPostales: (agenceId: string, command: AjouterAgenceCoordonneesPostalesCommand) => request.post<AgenceCoordonneesPostales>(`/Courtiers/agences/${agenceId}/coordonnees-postales`, command),
    filtrerAgenceCoordonneesPostales: (agenceId: string, filtre: string) => request.get<AgenceCoordonneesPostales[]>(`/Courtiers/agences/${agenceId}/coordonnees-postales?${filtre}`),
    recupererAgenceCoordonneesPostales: (agenceId: string, id: string) => request.get<AgenceCoordonneesPostales>(`/Courtiers/agences/${agenceId}/coordonnees-postales/${id}`),
    supprimerAgenceCoordonneesPostales: (agenceId: string, id: string) => request.del<AgenceCoordonneesPostales>(`/Courtiers/agences/${agenceId}/coordonnees-postales/${id}`),
    modifierAgenceCoordonneesPostales: (agenceId: string, command: ModifierAgenceCoordonneesPostalesCommand) => request.put<AgenceCoordonneesPostales>(`/Courtiers/agences/${agenceId}/coordonnees-postales/${command.coordonneesPostales?.id}`, command),
    restaurerAgenceCoordonneesPostales: (agenceId: string, id: string) => request.post<AgenceCoordonneesPostales>(`/Courtiers/agences/${agenceId}/coordonnees-postales/${id}/restaurer`, id),
    desactiverAgenceCoordonneesPostales: (agenceId: string, id: string) => request.post<AgenceCoordonneesPostales>(`/Courtiers/agences/${agenceId}/coordonnees-postales/${id}/desactiver`, id),
    filtrerAgencesCoordonneesPostales: (filtre: string) => request.get<AgenceCoordonneesPostales[]>(`/Courtiers/agences/coordonnees-postales/filtrer?${filtre}`),
}

const AgencesTelephone = {
    ajouterAgenceTelephone: (agenceId: string, command: AjouterAgenceTelephoneCommand) => request.post<AgenceTelephone>(`/Courtiers/agences/${agenceId}/telephones`, command),
    filtrerAgenceTelephone: (agenceId: string, filtre: string) => request.get<AgenceTelephone[]>(`/Courtiers/agences/${agenceId}/telephones?${filtre}`),
    recupererAgenceTelephone: (agenceId: string, id: string) => request.get<AgenceTelephone>(`/Courtiers/agences/${agenceId}/telephones/${id}`),
    supprimerAgenceTelephone: (agenceId: string, id: string) => request.del<AgenceTelephone>(`/Courtiers/agences/${agenceId}/telephones/${id}`),
    modifierAgenceTelephone: (agenceId: string, command: ModifierAgenceTelephoneCommand) => request.put<AgenceTelephone>(`/Courtiers/agences/${agenceId}/telephones/${command.telephone?.id}`, command),
    restaurerAgenceTelephone: (agenceId: string, id: string) => request.post<AgenceTelephone>(`/Courtiers/agences/${agenceId}/telephones/${id}/restaurer`, id),
    filtrerAgencesTelephones: (filtre: string) => request.get<AgenceTelephone[]>(`/Courtiers/agences/telephones/filtrer?${filtre}`),
}

const AgencesEmail = {
    ajouterAgenceEmail: (agenceId: string, command: AjouterAgenceEmailCommand) => request.post<AgenceEmail>(`/Courtiers/agences/${agenceId}/emails`, command),
    filtrerAgenceEmail: (agenceId: string, filtre: string) => request.get<AgenceEmail[]>(`/Courtiers/agences/${agenceId}/emails?${filtre}`),
    recupererAgenceEmail: (agenceId: string, id: string) => request.get<AgenceEmail>(`/Courtiers/agences/${agenceId}/emails/${id}`),
    supprimerAgenceEmail: (agenceId: string, id: string) => request.del<AgenceEmail>(`/Courtiers/agences/${agenceId}/emails/${id}`),
    modifierAgenceEmail: (agenceId: string, command: ModifierAgenceEmailCommand) => request.put<AgenceEmail>(`/Courtiers/agences/${agenceId}/emails/${command.email?.id}`, command),
    restaurerAgenceEmail: (agenceId: string, id: string) => request.post<AgenceEmail>(`/Courtiers/agences/${agenceId}/emails/${id}/restaurer`, id),
    filtrerAgencesEmails: (filtre: string) => request.get<AgenceEmail[]>(`/Courtiers/agences/emails/filtrer?${filtre}`),
}

const AgencesMomentCle = {
    supprimerAgenceMomentCle: (agenceId: string, id: string) => request.del<AgenceMomentCle>(`/Courtiers/agences/${agenceId}/moment-cle/${id}`),
    filtrerAgencesMomentsCles: (filtre: string) => request.get<AgenceMomentCle[]>(`/Courtiers/agences/moment-cle/filtrer?${filtre}`),
}

const Interlocuteurs = {
    ajouterInterlocuteur: (agenceId: string, command: AjouterInterlocuteurCommand) => request.post<Interlocuteur>(`/Courtiers/agences/${agenceId}/interlocuteurs`, command),
    recupererInterlocuteur: (agenceId: string, id: string) => request.get<Interlocuteur>(`/Courtiers/agences/${agenceId}/interlocuteurs/${id}`),
    supprimerInterlocuteur: (agenceId: string, id: string) => request.del<Interlocuteur>(`/Courtiers/agences/${agenceId}/interlocuteurs/${id}`),
    modifierInterlocuteur: (agenceId: string, command: ModifierInterlocuteurCommand) => request.put<Interlocuteur>(`/Courtiers/agences/${agenceId}/interlocuteurs/${command.interlocuteur?.id}`, command),
    echangerRepresentantLegal: (agenceId: string, command: EchangerRepresentantLegalCommand) => request.put<Interlocuteur>(`/Courtiers/agences/${agenceId}/interlocuteurs/echanger-representant`, command),
    restaurerInterlocuteur: (agenceId: string, id: string) => request.post<Interlocuteur>(`/Courtiers/agences/${agenceId}/interlocuteurs/${id}/restaurer`, id),
    desactiverInterlocuteur: (agenceId: string, id: string) => request.post<Interlocuteur>(`/Courtiers/agences/${agenceId}/interlocuteurs/${id}/desactiver`, id),
    reactiverInterlocuteur: (agenceId: string, id: string) => request.post<Interlocuteur>(`/Courtiers/agences/${agenceId}/interlocuteurs/${id}/reactiver`, id),
    filtrerInterlocuteurs: (filtre: string) => request.get<Interlocuteur[]>(`/Courtiers/interlocuteurs/filtrer?${filtre}`),
}

const InterlocuteursTelephone = {
    ajouterInterlocuteurTelephone: (agenceId: string, interlocuteurId: string, command: AjouterInterlocuteurTelephoneCommand) => request.post<InterlocuteurTelephone>(`/Courtiers/agences/${agenceId}/interlocuteurs/${interlocuteurId}/telephone`, command),
    filtrerInterlocuteurTelephone: (agenceId: string, interlocuteurId: string, filtre: string) => request.get<InterlocuteurTelephone[]>(`/Courtiers/agences/${agenceId}/interlocuteurs/${interlocuteurId}/telephone?${filtre}`),
    recupererInterlocuteurTelephone: (agenceId: string, interlocuteurId: string, id: string) => request.get<InterlocuteurTelephone>(`/Courtiers/agences/${agenceId}/interlocuteurs/${interlocuteurId}/telephone/${id}`),
    supprimerInterlocuteurTelephone: (agenceId: string, interlocuteurId: string, id: string) => request.del<InterlocuteurTelephone>(`/Courtiers/agences/${agenceId}/interlocuteurs/${interlocuteurId}/telephone/${id}`),
    modifierInterlocuteurTelephone: (agenceId: string, interlocuteurId: string, command: ModifierInterlocuteurTelephoneCommand) => request.put<InterlocuteurTelephone>(`/Courtiers/agences/${agenceId}/interlocuteurs/${interlocuteurId}/telephone/${command.telephone?.id}`, command),
    restaurerInterlocuteurTelephone: (agenceId: string, interlocuteurId: string, id: string) => request.post<InterlocuteurTelephone>(`/Courtiers/agences/${agenceId}/interlocuteurs/${interlocuteurId}/telephone/${id}/restaurer`, id),
    filtrerInterlocuteursTelephone: (filtre: string) => request.get<InterlocuteurTelephone[]>(`/Courtiers/interlocuteurs/telephone/filtrer?${filtre}`),
}

const InterlocuteursEmail = {
    ajouterInterlocuteurEmail: (agenceId: string, interlocuteurId: string, command: AjouterInterlocuteurEmailCommand) => request.post<InterlocuteurEmail>(`/Courtiers/agences/${agenceId}/interlocuteurs/${interlocuteurId}/email`, command),
    filtrerInterlocuteurEmail: (agenceId: string, interlocuteurId: string, filtre: string) => request.get<InterlocuteurEmail[]>(`/Courtiers/agences/${agenceId}/interlocuteurs/${interlocuteurId}/email?${filtre}`),
    recupererInterlocuteurEmail: (agenceId: string, interlocuteurId: string, id: string) => request.get<InterlocuteurEmail>(`/Courtiers/agences/${agenceId}/interlocuteurs/${interlocuteurId}/email/${id}`),
    supprimerInterlocuteurEmail: (agenceId: string, interlocuteurId: string, id: string) => request.del<InterlocuteurEmail>(`/Courtiers/agences/${agenceId}/interlocuteurs/${interlocuteurId}/email/${id}`),
    modifierInterlocuteurEmail: (agenceId: string, interlocuteurId: string, command: ModifierInterlocuteurEmailCommand) => request.put<InterlocuteurEmail>(`/Courtiers/agences/${agenceId}/interlocuteurs/${interlocuteurId}/email/${command.email?.id}`, command),
    restaurerInterlocuteurEmail: (agenceId: string, interlocuteurId: string, id: string) => request.post<InterlocuteurEmail>(`/Courtiers/agences/${agenceId}/interlocuteurs/${interlocuteurId}/email/${id}/restaurer`, id),
    filtrerInterlocuteursEmail: (filtre: string) => request.get<InterlocuteurEmail[]>(`/Courtiers/interlocuteurs/email/filtrer?${filtre}`),
}

const agent = {
    Notes,
    Taches,
    Agences,
    AgencesCoordonneesBancaires,
    AgencesCoordonneesPostales,
    AgencesTelephone,
    AgencesEmail,
    AgencesMomentCle,
    Interlocuteurs,
    InterlocuteursTelephone,
    InterlocuteursEmail
}

export default agent;
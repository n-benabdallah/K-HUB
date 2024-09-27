import axios, { AxiosError, AxiosResponse } from "axios";
import { CreerNoteCommand, ModifierNoteCommand, Note } from "../models/notes/Note";
import { toast } from "react-toastify";
import { store } from "../stores/Store";
import { PaginatedResult } from "../models/Pagination";
import { LienNote } from "../models/notes/LienNote";
import { CreerTacheCommand, ModifierTacheCommand, Tache } from "../models/taches/Tache";
import { LienTache } from "../models/taches/LienTache";

const sleep = (delay: number) => {
    return new Promise((resolve) => {
        setTimeout(resolve, delay)
    })
}

axios.defaults.baseURL = 'https://localhost:53191/api';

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
//TODO : remettre les noms en francais
const Notes = {
    list: (inclureSupprime: boolean) => request.get<LienNote[]>(`/Notes/filtrer-liens?InclureSupprime=${inclureSupprime}`),
    filter: (filtre: string) => request.get<LienNote[]>(`/Notes/filtrer-liens?${filtre}`),
    get: (id: string) => request.get<Note>(`/Notes/${id}`),
    creerNote: (command: CreerNoteCommand) => request.post<Note>('/Notes', command),
    update: (command: ModifierNoteCommand) => request.put<Note>(`/Notes/${command.note?.id}`, command),
    supprimerNote: (id: string) => request.del<Note>(`/Notes/${id}`),
    restore: (id: string) => request.post<Note>(`/Notes/${id}/restaurer`, id),
    publish: (id: string) => request.post<Note>(`/Notes/${id}/publier`, id),
}

const Taches = {
    list: (inclureSupprime: boolean) => request.get<LienTache[]>(`/Taches/filtrer-liens?InclureSupprime=${inclureSupprime}`),
    filter: (filtre: string) => request.get<LienTache[]>(`/Taches/filtrer-liens?${filtre}`),
    get: (id: string) => request.get<Tache>(`/Taches/${id}`),
    create: (command: CreerTacheCommand) => request.post<Tache>('/Taches', command),
    update: (command: ModifierTacheCommand) => request.put<Tache>(`/Taches/${command.tache?.id}`, command),
    delete: (id: string) => request.del<Tache>(`/Taches/${id}`),
    restore: (id: string) => request.post<Tache>(`/Taches/${id}/restaurer`, id),
    publish: (id: string) => request.post<Tache>(`/Taches/${id}/publier`, id),
}

const agent = {
    Notes,
    Taches
}

export default agent;
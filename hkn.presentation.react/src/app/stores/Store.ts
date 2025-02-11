import { createContext, useContext } from "react";
import AgenceCoordonneesBancairesStore from "./AgenceCoordonneesBancairesStore";
import AgenceCoordonneesPostalesStore from "./AgenceCoordonneesPostalesStore";
import AgenceEmailStore from "./AgenceEmailStore";
import AgenceStore from "./AgenceStore";
import AgenceTelephoneStore from "./AgenceTelephoneStore";
import CommonStore from "./CommonStore";
import InterlocuteurEmailStore from "./InterlocuteurEmailStore";
import InterlocuteurStore from "./InterlocuteurStore";
import InterlocuteurTelephoneStore from "./InterlocuteurTelephoneStore";
import NoteStore from "./NoteStore";
import TacheStore from "./TacheStore";

// TODO : voir pour regrouper les stores via héritage ou autre solution

interface Store {
    CommonStore: CommonStore;
    noteStore: NoteStore;
    tacheStore: TacheStore;
    agenceStore: AgenceStore;
    agenceCoordonneesBancairesStore: AgenceCoordonneesBancairesStore;
    agenceCoordonneesPostalesStore: AgenceCoordonneesPostalesStore;
    agenceEmailStore: AgenceEmailStore;
    agenceTelephoneStore: AgenceTelephoneStore;
    interlocuteurStore: InterlocuteurStore;
    interlocuteurEmailStore: InterlocuteurEmailStore;
    interlocuteurTelephoneStore: InterlocuteurTelephoneStore;
}

export const store: Store = {
    CommonStore: new CommonStore(),
    noteStore: new NoteStore(),
    tacheStore: new TacheStore(),
    agenceStore: new AgenceStore(),
    agenceCoordonneesBancairesStore: new AgenceCoordonneesBancairesStore(),
    agenceCoordonneesPostalesStore: new AgenceCoordonneesPostalesStore(),
    agenceEmailStore: new AgenceEmailStore(),
    agenceTelephoneStore: new AgenceTelephoneStore(),
    interlocuteurStore: new InterlocuteurStore(),
    interlocuteurEmailStore: new InterlocuteurEmailStore(),
    interlocuteurTelephoneStore: new InterlocuteurTelephoneStore()
}

export const StoreContext = createContext(store);

export function useStore() {
    return useContext(StoreContext);
}
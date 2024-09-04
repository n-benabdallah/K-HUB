import { createContext, useContext } from "react";
import CommonStore from "./CommonStore";
import NoteStore from "./NoteStore";
import TacheStore from "./TacheStore";

interface Store {
    CommonStore: CommonStore;
    noteStore: NoteStore;
    tacheStore: TacheStore;
}

export const store: Store = {
    CommonStore: new CommonStore(),
    noteStore: new NoteStore(),
    tacheStore: new TacheStore()
}

export const StoreContext = createContext(store);

export function useStore() {
    return useContext(StoreContext);
}
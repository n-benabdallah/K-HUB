import { createContext, useContext } from "react";
import CommonStore from "./CommonStore";
import NoteStore from "./NoteStore";

interface Store {
    CommonStore: CommonStore;
    NoteStore: NoteStore;
}

export const store: Store = {
    CommonStore: new CommonStore(),
    NoteStore: new NoteStore()
}

export const StoreContext = createContext(store);

export function useStore() {
    return useContext(StoreContext);
}
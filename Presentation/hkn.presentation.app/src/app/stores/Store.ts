import { createContext, useContext } from "react";
import CommonStore from "./CommonStore";
import NoteStore from "./NoteStore";

interface Store {
    CommonStore: CommonStore;
    noteStore: NoteStore;
}

export const store: Store = {
    CommonStore: new CommonStore(),
    noteStore: new NoteStore()
}

export const StoreContext = createContext(store);

export function useStore() {
    return useContext(StoreContext);
}
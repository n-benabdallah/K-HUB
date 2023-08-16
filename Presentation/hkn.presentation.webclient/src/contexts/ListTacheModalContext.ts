import React from "react";
import { INoteDTO } from "../models/INoteDTO";
import { SelectActions, selectTacheReducer } from "../reducers/selectTacheReducer";

export const ListTacheModalContext = React.useContext<INoteDTO | undefined>({} as any);
export const ListTacheModalDispatcherContext = React.useContext<React.Dispatch<SelectActions>>({} as any);
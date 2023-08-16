import { ITacheDTO } from "../models/ITacheDTO";

type Selected = { type: 'selected'; tache: ITacheDTO };
type Unselected = { type: 'unselected' };

export type SelectActions = Selected | Unselected;

export function selectTacheReducer(tache: ITacheDTO | undefined, action: SelectActions) {
  switch (action.type) {
    case 'selected': {
      return action.tache;
    }
    case 'unselected': {
      return undefined;
    }
    default: {
      return undefined;
    }
  }
}
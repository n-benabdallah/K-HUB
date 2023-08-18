import { createContext, useContext, useReducer } from 'react';
import { ITacheDTO } from '../models/ITacheDTO';

const SelectedTacheContext = createContext<ITacheDTO | undefined>(undefined);
const SelectedTacheDispatchContext = createContext<React.Dispatch<SelectedTacheActions>>({} as any);

type Selected = { type: 'selected', tache: ITacheDTO }
type UnSelected = { type: 'unselected' }

export type SelectedTacheActions = Selected | UnSelected; 

interface IProps {
  children: React.ReactNode;
}

export function SelectedTacheProvider(props: IProps) {
  const [tache, dispatch] = useReducer(
    selectedTacheReducer,
    undefined
  );

  return (
    <SelectedTacheContext.Provider value={tache}>
      <SelectedTacheDispatchContext.Provider value={dispatch}>
        {props.children}
      </SelectedTacheDispatchContext.Provider>
    </SelectedTacheContext.Provider>
  );
}

export function useSelectedTache() {
  return useContext(SelectedTacheContext);
}

export function useSelectedTacheDispatch() {
  return useContext(SelectedTacheDispatchContext);
}

function selectedTacheReducer(tache: ITacheDTO | undefined, action: SelectedTacheActions) {
  switch (action.type) {
    case 'selected': {
      return action.tache;
    }
    case 'unselected': {
      return undefined;
    }
    default: {
      throw Error('Unknown action: ');
    }
  }
}
import React, { createContext, useContext, useReducer } from 'react';
import { ITacheDTO } from '../models/ITacheDTO';

interface ITacheContext {
  taches: ITacheDTO[];
  selected: ITacheDTO | undefined;
  changeAffectationQueue: ITacheDTO[];
}

const TachesContext = createContext<ITacheContext>({} as any);
const TachesDispatchContext = createContext<React.Dispatch<TachesActions>>({} as any);

type Selected = { type: 'selected', tache: ITacheDTO }
type UnSelected = { type: 'unselected' }
type Initialize = { type: 'initialize', taches: ITacheDTO[] }
type Add = { type: 'add', tache: ITacheDTO }
type ChangeAffectation = { type: 'change_affectation', tache: ITacheDTO, userId: string | undefined }
type DequeueChangeAffectation = { type: 'dequeue_change_affectation', tache: ITacheDTO }

export type TachesActions = Initialize | Add | Selected | UnSelected | ChangeAffectation | DequeueChangeAffectation; 

interface IProps {
  taches: ITacheDTO[];
  children: React.ReactNode;
}

export function TachesProvider(props: IProps) {
  const [tache, dispatch] = useReducer(
    tachesReducer,
    { taches: [], selected: undefined, changeAffectationQueue: [] } as ITacheContext
  );

  React.useEffect(() => {
    dispatch({ type: 'initialize', taches: props.taches })
  }, [props.taches])

  return (
    <TachesContext.Provider value={tache}>
      <TachesDispatchContext.Provider value={dispatch}>
        {props.children}
      </TachesDispatchContext.Provider>
    </TachesContext.Provider>
  );
}

export function useTaches() {
  return useContext(TachesContext);
}

export function useTachesDispatch() {
  return useContext(TachesDispatchContext);
}

function tachesReducer(state: ITacheContext, action: TachesActions) {
  switch (action.type) {
    case 'selected': {
      return {...state, selected: action.tache};
    }
    case 'unselected': {
      return {...state, selected: undefined};
    }
    case 'initialize': {
      return {...state, taches: action.taches};
    }
    case 'add': {
      return {...state, taches: [...state.taches, action.tache]};
    }
    case 'change_affectation': {
      let selected = undefined;
      if (state.selected) {
        selected = {...state.selected, affectationMembreId: action.userId }
      }
      return {...state, 
        changeAffectationQueue: [...state.changeAffectationQueue, { ...action.tache, affectationMembreId: action.userId }],
        selected: selected
      };
    }
    case 'dequeue_change_affectation': {
      return {...state, changeAffectationQueue: [...state.changeAffectationQueue.filter(tache => tache.id !== action.tache.id)]};
    }
    default: {
      throw new Error(`Unknown action`);
    }
  }
}
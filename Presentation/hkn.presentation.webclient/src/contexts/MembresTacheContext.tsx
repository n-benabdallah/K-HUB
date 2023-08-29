import React from "react";
import { IMembreDTO } from "../models/IMembreDTO";

const MembresTacheContext = React.createContext<IMembreDTO[]>([]);

interface IProps {
  membres: IMembreDTO[];
  children: React.ReactNode;
}

export function MembresProvider(props: IProps) {
  const [membres, setMembres] = React.useState<IMembreDTO[]>([]);

  React.useEffect(() => {
    if(props.membres) {
      setMembres(props.membres);
    }
  }, [props.membres]);

  return (
    <MembresTacheContext.Provider value={membres}>
      {props.children}
    </MembresTacheContext.Provider>
  );
}

export function useMembres() {
  return React.useContext(MembresTacheContext);
}
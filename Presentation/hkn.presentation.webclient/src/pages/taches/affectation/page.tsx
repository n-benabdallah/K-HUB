import { ITacheDTO } from "../../../models/ITacheDTO";
import useSWR from "swr";
import { IUserDTO } from "../../../models/IUserDTO";
import TacheBoard from "../../../components/taches/kanban/TacheBoard";
import TacheModal from "../../../components/taches/modals/TacheModal";
import { TachesProvider } from "../../../contexts/TachesContext";
import { UsersProvider } from "../../../contexts/UsersContext";
import { MembresProvider } from "../../../contexts/MembresTacheContext";
import React from "react";
import TacheWrapper from "../../../components/taches/wrappers/TacheWrapper";
import { IMembreDTO } from "../../../models/IMembreDTO";

export default function Page() {
  const { data: dataUsers } = useSWR<IUserDTO[]>(`/users`);
  const { data: dataMembres } = useSWR<IMembreDTO[]>(`/taches/membres`);
  const { data: dataTaches, error: errorTaches } = useSWR<ITacheDTO[]>(`/taches`);

  React.useEffect(() => {
    
  });

  if (errorTaches) {
    return errorTaches;
  }

  if (!dataTaches && !errorTaches) {
    return 'Loading ...';
  }

  return (
    <>
      <UsersProvider users={dataUsers!}>
        <MembresProvider membres={dataMembres!}>
          <TachesProvider taches={dataTaches!}>
            <TacheWrapper>
              <TacheBoard />
              <TacheModal />
            </TacheWrapper>
          </TachesProvider>
        </MembresProvider>
      </UsersProvider>
    </>
  )
}
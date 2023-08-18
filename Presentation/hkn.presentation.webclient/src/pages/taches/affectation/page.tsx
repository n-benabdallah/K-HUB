import { ITacheDTO } from "../../../models/ITacheDTO";
import useSWR from "swr";
import { IUserDTO } from "../../../models/IUserDTO";
import TacheBoard from "../../../components/taches/kanban/TacheBoard";
import TacheModal from "../../../components/taches/modals/TacheModal";
import { TachesProvider } from "../../../contexts/TachesContext";
import { UsersProvider } from "../../../contexts/UsersContext";
import React from "react";
import TacheWrapper from "../../../components/taches/wrappers/TacheWrapper";

export default function Page() {
  const { data: dataUsers, error: errorUsers } = useSWR<IUserDTO[]>(`/users`);
  const { data: dataTaches, error: errorTaches, mutate } = useSWR<ITacheDTO[]>(`/taches`);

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
        <TachesProvider taches={dataTaches!}>
          <TacheWrapper>
            <TacheBoard />
            <TacheModal />
          </TacheWrapper>
        </TachesProvider>
      </UsersProvider>
    </>
  )
}
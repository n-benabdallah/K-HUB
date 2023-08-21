import React from "react";
import { IUserDTO } from "../models/IUserDTO";

const UsersContext = React.createContext<IUserDTO[]>([]);

interface IProps {
  users: IUserDTO[];
  children: React.ReactNode;
}

export function UsersProvider(props: IProps) {
  const [users, setUsers] = React.useState<IUserDTO[]>([]);

  React.useEffect(() => {
    if(props.users) {
      setUsers(props.users);
    }
  }, [props.users]);

  return (
    <UsersContext.Provider value={users}>
      {props.children}
    </UsersContext.Provider>
  );
}

export function useUsers() {
  return React.useContext(UsersContext);
}
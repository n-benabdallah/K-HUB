import React from 'react';

interface IContext {
  email?: string;
  setEmail: (email: string) => void;
}

export const AuthenticationContext = React.createContext<IContext>({
  email: undefined,
  setEmail: () => {}
});
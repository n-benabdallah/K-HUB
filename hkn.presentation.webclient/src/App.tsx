import { Helmet } from 'react-helmet';
import { createSignalRContext } from "react-signalr";
import {
  createBrowserRouter,
  RouterProvider,
} from "react-router-dom";

import MainLayout from './components/layouts/MainLayout';
import HomePage from './pages/page';
import ProjetsPage from './pages/projets/page';
import ProjetPage from './pages/projets/[id]/page';
import axios from 'axios';
import { API_URL } from './environment';
import AuthenticationLayout from './components/layouts/AuthenticationLayout';
import LoginPage from './pages/authentification/login/page';
import { AuthenticationContext } from './contexts/AuthenticationContext';
import React from 'react';
import { SWRConfig } from 'swr';
import { Provider as ProjectSignalRProvider } from './contexts/ProjetSignalRContext';

const router = createBrowserRouter([
  {
    path: "/",
    element: <MainLayout />,
    children: [
      {
        path: "/",
        element: <HomePage />
      },
      {
        path: "/projets",
        element: <ProjetsPage />
      },
      {
        path: "/projets/:projetId",
        element: <ProjetPage />
      }
    ]
  },
  {
    path: '/authentification',
    element: <AuthenticationLayout />,
    children: [
      {
        path: '/authentification/login',
        element: <LoginPage />
      }
    ]
  }
]);

function App() {
  const [email, setEmail] = React.useState<string | undefined>(undefined);

  return (
    <div>
      <Helmet>
        <script src="https://cdnjs.cloudflare.com/ajax/libs/flowbite/1.7.0/flowbite.min.js"></script>
      </Helmet>
      <AuthenticationContext.Provider value={{email, setEmail}}>
        <SWRConfig value={{
          refreshInterval: 10000,
          fetcher: async (path) => {
            const result = await axios.get(`${API_URL}/api${path}`, { headers: { Authorization: email }});
            return result.data;
          }
        }}>
          <ProjectSignalRProvider connectEnabled={email !== undefined}
                    url={`${API_URL}/projetHub`}
                    accessTokenFactory={() => email as string}
                    dependencies={[email]}
                    automaticReconnect
                    >
            <RouterProvider router={router} />
          </ProjectSignalRProvider>
        </SWRConfig>
      </AuthenticationContext.Provider>
    </div>
  );
}

export default App;

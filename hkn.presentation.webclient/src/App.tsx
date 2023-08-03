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
import React from 'react';
import { SWRConfig } from 'swr';
import { Provider as ProjectSignalRProvider } from './contexts/ProjetSignalRContext';
import { OidcProvider, OidcSecure } from '@axa-fr/react-oidc';
import { configuration } from './configurations/oidcConfiguration';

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
        element: <OidcSecure><ProjetsPage /></OidcSecure>
      },
      {
        path: "/projets/:projetId",
        element: <OidcSecure><ProjetPage /></OidcSecure>
      }
    ]
  },
  /* {
    path: '/authentification',
    element: <AuthenticationLayout />,
    children: [
      {
        path: '/authentification/login',
        element: <LoginPage />
      }
    ]
  } */
]);

function App() {
  const [email, setEmail] = React.useState<string | undefined>(undefined);

  return (
    <div>
      <Helmet>
        <script src="https://cdnjs.cloudflare.com/ajax/libs/flowbite/1.7.0/flowbite.min.js"></script>
      </Helmet>
      <OidcProvider configuration={configuration}>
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
      </OidcProvider>
    </div>
  );
}

export default App;

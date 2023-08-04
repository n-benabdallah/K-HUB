import { Helmet } from 'react-helmet';
import {
  createBrowserRouter,
  RouterProvider,
} from "react-router-dom";

import MainLayout from './components/layouts/MainLayout';
import HomePage from './pages/page';
import ProjetsPage from './pages/projets/page';
import ProjetPage from './pages/projets/[id]/page';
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
  return (
    <div>
      <Helmet>
        <script src="https://cdnjs.cloudflare.com/ajax/libs/flowbite/1.7.0/flowbite.min.js"></script>
      </Helmet>
      <OidcProvider configuration={configuration}>
        <RouterProvider router={router} />
      </OidcProvider>
    </div>
  );
}

export default App;

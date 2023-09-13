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
import TachesPage from './pages/taches/page';
import CreateTachePage from './pages/taches/create/page';
import AffectationTachePage from './pages/taches/affectation/page';
import AdressesPage from './pages/adresses/page';
import DocumentsPage from './pages/documents/pdf/page';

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
      },
      {
        path: "/taches",
        element: <OidcSecure><TachesPage /></OidcSecure>
      },
      {
        path: "/taches/cree",
        element: <OidcSecure><CreateTachePage /></OidcSecure>
      },
      {
        path: "/taches/affectation",
        element: <OidcSecure><AffectationTachePage /></OidcSecure>
      },
      {
        path: "/adresses",
        element: <OidcSecure><AdressesPage /></OidcSecure>
      },
      {
        path: "/documents",
        element: <OidcSecure><DocumentsPage /></OidcSecure>
      },
    ]
  },
]);

function App() {

  return (
    <div>
      <Helmet>
        <title>Hoken</title>
      </Helmet>
      <OidcProvider configuration={configuration}>
        <RouterProvider router={router} />
      </OidcProvider>
    </div>
  );
}

export default App;

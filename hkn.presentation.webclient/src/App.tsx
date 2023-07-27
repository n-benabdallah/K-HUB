import { Helmet } from 'react-helmet';
import {
  createBrowserRouter,
  RouterProvider,
} from "react-router-dom";

import { QueryClient, QueryClientProvider, QueryFunction } from 'react-query';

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

const defaultQueryFn = async ({ queryKey }: any) => {
  const { data } = await axios.get(
    `${API_URL}/api${queryKey[0]}`,
    { headers: { Authorization: queryKey[1]}}
  )
  return data
}


function App() {
  const [email, setEmail] = React.useState<string | undefined>(undefined);

  const queryClient = new QueryClient({
    defaultOptions: {
      queries: {
        queryFn: defaultQueryFn
      }
    }
  });

  return (
    <div>
      <Helmet>
        <script src="https://cdnjs.cloudflare.com/ajax/libs/flowbite/1.7.0/flowbite.min.js"></script>
      </Helmet>
      <AuthenticationContext.Provider value={{email, setEmail}}>
        <QueryClientProvider client={queryClient}>
          <RouterProvider router={router} />
        </QueryClientProvider>
      </AuthenticationContext.Provider>
    </div>
  );
}

export default App;

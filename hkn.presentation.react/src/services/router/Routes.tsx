import { RouteObject, createBrowserRouter } from "react-router-dom";
import Courtiers from "../../pages/courtiers/{id}/Courtiers";
import App from "../../pages/App";

//import Taches from "../../features/taches/Taches";

export const routes: RouteObject[] = [
    {
        path: '/',
        element: <App />,
        children: [
            {
                path: 'courtier/:id', element: <Courtiers agenceId={""} />
            },
            //{ path: 'taches/', element: <Taches /> },
        ]
    },
]

export const router = createBrowserRouter(routes);
import { RouteObject, createBrowserRouter } from "react-router-dom";
//import Taches from "../../features/taches/Taches";
import Courtiers from "../../scenes/courtiers/Courtiers";
import App from "../layout/App";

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
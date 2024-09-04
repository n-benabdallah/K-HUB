import { RouteObject, createBrowserRouter } from "react-router-dom";
import Notes from "../../features/notes/Notes";
//import Taches from "../../features/taches/Taches";
import App from "../layout/App";

export const routes: RouteObject[] = [
    {
        path: '/',
        element: <App />,
        children: [
            { path: 'notes/', element: <Notes /> },
            //{ path: 'taches/', element: <Taches /> },
        ]
    },
]

export const router = createBrowserRouter(routes);
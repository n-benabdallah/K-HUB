import { RouteObject, createBrowserRouter } from "react-router-dom";
import Notes from "../../features/notes/Notes";
import App from "../layout/App";

export const routes: RouteObject[] = [
    {
        path: '/',
        element: <App />,
        children: [
            { path: 'notes/', element: <Notes /> },
        ]
    },
]

export const router = createBrowserRouter(routes);
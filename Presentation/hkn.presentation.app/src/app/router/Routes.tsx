import { RouteObject, createBrowserRouter } from "react-router-dom";
import NoteDetails from "../../features/notes/NoteDetails";
import App from "../layout/App";

export const routes: RouteObject[] = [
    {
        path: '/',
        element: <App />,
        children: [
            { path: ':id', element: <NoteDetails /> },
            { path: 'notes/:id', element: <NoteDetails /> },
        ]
    },
]

export const router = createBrowserRouter(routes);
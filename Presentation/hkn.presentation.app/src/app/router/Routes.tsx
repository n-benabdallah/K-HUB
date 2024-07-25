import { RouteObject, createBrowserRouter } from "react-router-dom";
import NoteDetails from "../../features/notes/NoteDetails";
import App from "../layout/App";
import NotesList from "../../features/notes/NotesList";
import NoteFiche from "../../features/notes/NoteFiche";

export const routes: RouteObject[] = [
    {
        path: '/',
        element: <App />,
        children: [
            { path: ':id', element: <NoteDetails /> },
            { path: 'notes/:id', element: <NoteFiche /> },
            { path: 'notes/', element: <NotesList /> },
        ]
    },
]

export const router = createBrowserRouter(routes);
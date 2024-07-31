import { RouteObject, createBrowserRouter } from "react-router-dom";
import NoteDetails from "../../features/notes/NoteDetails";
import App from "../layout/App";
import NotesList from "../../features/notes/NotesList";
import NoteFiche from "../../features/notes/NoteFiche";
import NoteCreate from "../../features/notes/NoteCreate";
import NoteUpdate from "../../features/notes/NoteUpdate";
import NotesUpdateList from "../../features/notes/NotesUpdateList";
import NotesFilter from "../../features/notes/NotesFilter";
import Notes from "../../features/notes/Notes";

export const routes: RouteObject[] = [
    {
        path: '/',
        element: <App />,
        children: [
            { path: ':id', element: <NoteDetails /> },
            { path: 'notes/notes', element: <Notes /> },
            { path: 'notes/', element: <NotesList /> },
            { path: 'notes/:id', element: <NoteFiche /> },
            { path: 'notes/filter', element: <NotesFilter /> },
            { path: 'notes/create', element: <NoteCreate /> },
            { path: 'notes/update/', element: <NotesUpdateList /> },
            { path: 'notes/update/:id', element: <NoteUpdate /> },
        ]
    },
]

export const router = createBrowserRouter(routes);
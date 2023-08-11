import useSWR from 'swr';

import Tache from "./Tache";
import { INoteDTO } from '../models/INoteDTO';

export default function TachesPage() {
  const { data: dataNotes, error: errorNotes } = useSWR<INoteDTO[]>(`/projets/17b10dee-16e4-4aa9-64d1-08db8f4c5554/notes`);

    return(
        <>
            <div className='flex flex-col items-center gap-8'>
                Taches
                <div className='w-full'>
                  <Tache notes={dataNotes!} />
                </div>
            </div>
        </>
    )
}
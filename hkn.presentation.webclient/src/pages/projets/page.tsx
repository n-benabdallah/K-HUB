import useSWR from 'swr'

import { IProjetDTO } from "../../models/IProjetDTO";
import ProjetsTable from "../../components/projets/tables/ProjetsTable";
import SimpleLoader from "../../components/loaders/SimpleLoader";

export default function ProjetsPage() {
    const { data, error } = useSWR<IProjetDTO[]>('/projets');

    if (!data && !error) {
        return (
        <>
            <SimpleLoader />
        </>
        )
    }

    return(
        <>
            <div className='flex flex-col items-center'>
                <ProjetsTable projets={data!} />
            </div>
        </>
    )
}
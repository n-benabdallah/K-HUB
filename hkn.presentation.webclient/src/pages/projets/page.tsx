import { useQuery } from "react-query";
import { API_URL } from "../../environment"
import { IProjetDTO } from "../../models/IProjetDTO";
import ProjetsTable from "../../components/projets/tables/ProjetsTable";
import SimpleLoader from "../../components/loaders/SimpleLoader";
import { useContext } from "react";
import { AuthenticationContext } from "../../contexts/AuthenticationContext";

export default function ProjetsPage() {
    const { email } = useContext(AuthenticationContext);
    const query = useQuery<IProjetDTO[]>({ queryKey: [`/projets`, email]});

    if (query.isLoading) {
        return (
        <>
            <SimpleLoader />
        </>
        )
    }

    return(
        <>
            <ProjetsTable projets={query.data!} />
        </>
    )
}
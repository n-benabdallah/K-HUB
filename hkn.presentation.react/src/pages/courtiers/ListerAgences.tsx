/* eslint-disable react-refresh/only-export-components */
import { Button } from "antd";
import { observer } from "mobx-react-lite";
import { useEffect, useState } from "react";
import { BoutonSizeEnum } from "../../composants/commun/BoutonEnum";
import ReturnDiv from "../../composants/commun/ReturnDiv";
import { Agence } from "../../services/models/courtiers/agences/Agence";
import { useStore } from "../../services/stores/Store";
import Courtiers from "./{id}/Courtiers";

export default observer(function ListerAgences() {
    const { agenceStore } = useStore();
    const { listerAgencesFeature } = agenceStore;
    const [localAgences, setLocalAgences] = useState(agenceStore.Agences);
    const [selectAgence, setSelectAgence] = useState(false);
    const [selectedAgenceId, setSelectedAgenceId] = useState(agenceStore.Agence?.id);


    useEffect(() => {
        listerAgencesFeature()
            .then(() => {
                console.log(agenceStore.Agences);
                setLocalAgences(agenceStore.Agences);
            })
    }, [listerAgencesFeature])

    

    return (
        <ReturnDiv
            content={
                <>
                    {selectAgence ?
                        <Courtiers agenceId={selectedAgenceId!} />
                        :
                        <ul>
                            {localAgences?.map((agence: Agence) => (
                                <li>
                                    <Button onClick={() => { setSelectAgence(true); setSelectedAgenceId(agence.id) }} size={BoutonSizeEnum.small}>{agence.nomCommercial}</Button>
                                </li>
                            ))}
                        </ul>
                    }
                </>
            }
        />
    );
});
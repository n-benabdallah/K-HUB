/* eslint-disable react-refresh/only-export-components */
import { observer } from "mobx-react-lite";
import { useEffect, useState } from "react";
import { Button } from "antd";
import { Agence } from "../../app/models/courtiers/agences/Agence";
import { useStore } from "../../app/stores/Store";
import Courtiers from "../../pages/Courtiers";
import ReturnDiv from "../composants/ReturnDiv";
import { BoutonSizeEnum } from "../composants/BoutonEnum";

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
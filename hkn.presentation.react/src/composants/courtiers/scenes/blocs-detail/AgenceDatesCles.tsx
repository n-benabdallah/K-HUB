/* eslint-disable react-refresh/only-export-components */
import { Timeline } from "antd";
import { observer } from "mobx-react-lite";
import { useEffect, useState } from "react";
import { Agence } from "../../../../services/models/courtiers/agences/Agence";
import { EvenementEnum, EvenementColor } from "../../../../services/models/courtiers/agences/AgenceEvenementEnum";
import { FiltrerAgenceMomentCleCommand } from "../../../../services/models/courtiers/agences/AgenceMomentCle";
import { useStore } from "../../../../services/stores/Store";
import ReturnDiv from "../../../commun/ReturnDiv";

interface IMyProps {
    agence: Agence | undefined
}

export default observer(function AgenceDatesCles (props: IMyProps) {
    const { agenceStore } = useStore();
    const { filtrerAgencesMomentsClesFeature } = agenceStore;
    const [momentsCles, setMomentsCles] = useState<{ label: string; children: EvenementEnum | string; color: string; }[]>();

    useEffect(() => {
        const momentCleFiltre = new FiltrerAgenceMomentCleCommand();
        momentCleFiltre.agenceId = props.agence?.id;
        filtrerAgencesMomentsClesFeature(momentCleFiltre)
            .then(() => {
                const items: { label: string; children: EvenementEnum | string; color: string; }[] = [];
                agenceStore.AgenceMomentsCles?.map(moment => (
                    items.push({ label: moment.evenementDate.toString().substr(0, 10), children: moment.evenement, color: EvenementColor[moment.evenement] })
                ))
                setMomentsCles(items);
            })
    }, [filtrerAgencesMomentsClesFeature, props.agence])

    return (
        <ReturnDiv
            content={
                <Timeline
                    mode={"left"}
                    items={momentsCles}
                    style={{ width: "35%", marginBottom: "-8%" }}
                />
            }
        />
    );
});
/* eslint-disable react-refresh/only-export-components */
import { ConfigProvider, Timeline } from "antd";
import { observer } from "mobx-react-lite";
import { useEffect, useState } from "react";
import { Agence } from "../../app/models/courtiers/agences/Agence";
import { AgenceEvenementEnum } from "../../app/models/courtiers/agences/AgenceEvenementEnum";
import { useStore } from "../../app/stores/Store";
import ReturnDiv from "../composants/ReturnDiv";

interface IMyProps {
    agence: Agence | undefined
}

export default observer(function AgenceDatesCles (props: IMyProps) {
    const { agenceStore } = useStore();
    const { filtrerAgencesMomentsClesFeature } = agenceStore;
    const [momentsCles, setMomentsCles] = useState<{ label: string; children: AgenceEvenementEnum | string; color: string; }[]>();

    useEffect(() => {
        filtrerAgencesMomentsClesFeature("AgenceId=" + props.agence?.id)
            .then(() => {
                const items: { label: string; children: AgenceEvenementEnum | string; color: string; }[] = [];
                agenceStore.AgenceMomentsCles?.map(moment => (
                    items.push({ label: moment.evenementDate.toString().substr(0, 10), children: moment.evenement, color: moment.evenement == "Suspension" ? "orange" : moment.evenement == "Fermeture" ? "orange" : moment.evenement == "Radiation" ? "red" :moment.evenement == "Inscription" ? "blue" : "green" })
                ))
                setMomentsCles(items);
            })
    }, [filtrerAgencesMomentsClesFeature, props.agence])

    return (
        <ReturnDiv
            content={
                <ConfigProvider
                    theme={{
                        components: {
                            Timeline: {
                                tailColor: "#0568b4",
                                tailWidth: "1px"
                            },
                        },
                    }}
                >
                    <Timeline
                        mode={"left"}
                        items={momentsCles}
                        style={{ width: "300px", borderColor: "#0568b4" }}
                    />
                </ConfigProvider>
            }
        />
    );
});
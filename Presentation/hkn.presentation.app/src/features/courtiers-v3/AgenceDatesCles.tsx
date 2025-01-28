/* eslint-disable react-refresh/only-export-components */
import { ConfigProvider, Flex, Timeline } from "antd";
import { observer } from "mobx-react-lite";
import { useEffect, useState } from "react";
import { Agence } from "../../app/models/courtiers/agences/Agence";
import { useStore } from "../../app/stores/Store";

interface IMyProps { agence: Agence }
export default observer(function AgenceDatesCles (props: IMyProps) {
    const { agenceStore } = useStore();
    const { filtrerAgencesMomentsClesFeature } = agenceStore;
    const [momentsCles, setMomentsCles] = useState();

    useEffect(() => {
        filtrerAgencesMomentsClesFeature("AgenceId=" + props.agence?.id)
            .then(() => {
                const items = [];
                agenceStore.AgenceMomentsCles?.map(moment => (
                    items.push({ label: moment.evenementDate.toString().substr(0, 10), children: moment.evenement, color: moment.evenement == "Suspension" ? "orange" : moment.evenement == "Fermeture" ? "orange" : moment.evenement == "Radiation" ? "red" :moment.evenement == "Inscription" ? "blue" : "green" })
                ))
                setMomentsCles(items);
        })
    }, [filtrerAgencesMomentsClesFeature, props.agence])

    return (
        <Flex justify="left" align="center">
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
        </Flex>
    );
});
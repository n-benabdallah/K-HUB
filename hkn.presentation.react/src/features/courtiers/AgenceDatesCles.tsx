/* eslint-disable react-refresh/only-export-components */
import { ConfigProvider, Timeline } from "antd";
import { observer } from "mobx-react-lite";
import { useEffect, useState } from "react";
import { Agence } from "../../app/models/courtiers/agences/Agence";
import { EvenementEnum, EvenementColor } from "../../app/models/courtiers/agences/AgenceEvenementEnum";
import { useStore } from "../../app/stores/Store";
import ReturnDiv from "../composants/ReturnDiv";
import { colors } from "../../app/models/courtiers/common/GlobalTheme";

interface IMyProps {
    agence: Agence | undefined
}

export default observer(function AgenceDatesCles (props: IMyProps) {
    const { agenceStore } = useStore();
    const { filtrerAgencesMomentsClesFeature } = agenceStore;
    const [momentsCles, setMomentsCles] = useState<{ label: string; children: EvenementEnum | string; color: string; }[]>();

    useEffect(() => {
        filtrerAgencesMomentsClesFeature("AgenceId=" + props.agence?.id)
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
                <ConfigProvider
                    theme={{
                        components: {
                            Timeline: {
                                tailColor: colors.PrincipalBlue,
                                tailWidth: "1px"
                            },
                        },
                    }}
                >
                    <Timeline
                        mode={"left"}
                        items={momentsCles}
                        style={{ width: "35%", borderColor: colors.PrincipalBlue }}
                    />
                </ConfigProvider>
            }
        />
    );
});
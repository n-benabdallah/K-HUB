/* eslint-disable react-refresh/only-export-components */
import { Flex, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { Interlocuteur } from "../../app/models/courtiers/interlocuteurs/Interlocuteur";

interface IMyProps {
    representantLegal: Interlocuteur | undefined,
    interlocuteurs: Interlocuteur[],
    setActiveKey: (arg0: string) => void
}

export default observer(function ResumeAgenceInterlocuteurs(props: IMyProps) {
    const [hover, setHover] = useState(false);

    return (
        <div onMouseEnter={() => setHover(true)} onMouseLeave={() => setHover(false)}>
            <Flex justify="leff" align="center" style={{ height: '100%'}}>
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap', color: "black" }}>
                    <div style={hover ? { fontWeight: "bold" } : {}}>
                        {props.representantLegal != undefined ? props.representantLegal.civilite + " " + props.representantLegal.nom : "Non renseigne"}
                    </div>
                    <div style={hover ? { fontWeight: "bold" } : {}}>
                        + {props.interlocuteurs != undefined && props.interlocuteurs.length > 0 ? props.interlocuteurs.length - 1 : 0} collaborateur{props.interlocuteurs?.length == 2 ? "" : "s"}
                    </div>
                </Typography.Title>
            </Flex>
            <br />
            <a onClick={() => props.setActiveKey("3")} style={{ position: "absolute", bottom: "15px"}} >voir plus</a>
        </div>
    );
});
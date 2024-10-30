/* eslint-disable react-refresh/only-export-components */
import { Flex, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { Interlocuteur } from "../../app/models/courtiers/interlocuteurs/Interlocuteur";
import { useState } from "react";

interface IMyProps { interlocuteurs: Interlocuteur[], representantLegal: Interlocuteur }

export default observer(function ResumeAgenceInterlocuteurs(props: IMyProps) {
    const [hover, setHover] = useState(false);

    return (
        <div onMouseEnter={() => setHover(true)}
            onMouseLeave={() => setHover(false)}
            style={hover ? { border: "2px solid lightgray", backgroundColor: "#f5f6f7" } : { border: "1px solid lightgray", backgroundColor: "transparent" }}
        >
            <Flex justify="center" align="center" style={{ height: '100%', cursor: "pointer" }}>
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap' }}>
                    <p style={hover ? { fontWeight: "bold" } : {}}>Representant legal : {props.representantLegal != undefined ? props.representantLegal.civilite + " " + props.representantLegal.nom : "Non renseigne"}</p>
                    <p style={hover ? { fontWeight: "bold" } : {}}>+ {props.interlocuteurs != undefined && props.interlocuteurs.length > 0 ? props.interlocuteurs.length - 1 : 0} collaborateurs</p>
                </Typography.Title>
            </Flex>
        </div>
    );
});
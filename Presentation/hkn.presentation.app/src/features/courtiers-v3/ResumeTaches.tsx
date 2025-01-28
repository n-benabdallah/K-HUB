/* eslint-disable react-refresh/only-export-components */
import { Flex, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { LienTache } from "../../app/models/taches/LienTache";
import ListeTaches from "../taches-v3/ListeTaches";

interface IMyProps { liensTaches: LienTache[], setActiveKey, actionsDisabeled }
const nbTachesAffichees = 2;

export default observer(function ResumeTaches(props: IMyProps) {
    const [hover, setHover] = useState(false);

    return (
        <div onMouseEnter={() => setHover(true)}
            onMouseLeave={() => setHover(false)}
            //style={hover ? { height: '100%', border: "2px solid lightgray", backgroundColor: "#f5f6f7" } : { height: '100%', border: "1px solid lightgray", backgroundColor: "transparent" }}
        >
            <Flex justify="left" align="center">
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap', color: "black" }}>
                    <div style={hover ? { fontWeight: "bold" } : {}}>{props.liensTaches != undefined ? props.liensTaches.length + " taches associees" : "0 taches associees"}</div>
                </Typography.Title>
            </Flex>
            <div style={{ paddingLeft: "10px", paddingRight: "10px" }}>
                {props.liensTaches?.length > 0 ?
                    <ListeTaches localLiensTaches={props.liensTaches?.slice(-nbTachesAffichees)} actionsDisabeled={props.actionsDisabeled} />
                    : <div>Aucune tache associee</div>
                }
            </div>
            <a onClick={() => props.setActiveKey("7")} style={{ position: "absolute", bottom: "15px" }}>voir plus</a>
        </div>
    );
});
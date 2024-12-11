/* eslint-disable react-refresh/only-export-components */
import { Flex, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { LienTache } from "../../app/models/taches/LienTache";
import ListeTaches from "../taches/ListeTaches";

interface IMyProps { liensTaches: LienTache[], setAffichage }
const nbTachesAffichees = 2;

export default observer(function ResumeTaches(props: IMyProps) {
    const [hover, setHover] = useState(false);

    return (
        <div onMouseEnter={() => setHover(true)}
            onMouseLeave={() => setHover(false)}
            //style={hover ? { height: '100%', border: "2px solid lightgray", backgroundColor: "#f5f6f7" } : { height: '100%', border: "1px solid lightgray", backgroundColor: "transparent" }}
        >
            <Flex justify="center" align="center">
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap' }}>
                    <p style={hover ? { fontWeight: "bold" } : {}}>{props.liensTaches != undefined ? props.liensTaches.length + " taches associees" : "0 taches associees"}</p>
                </Typography.Title>
            </Flex>
            <div style={{ paddingLeft: "10px", paddingRight: "10px" }}>
                {props.liensTaches?.length > 0 ?
                    <ListeTaches localLiensTaches={props.liensTaches?.slice(-nbTachesAffichees)} />
                    : <p>Aucune tache associee</p>
                }
            </div>
            <a onClick={() => props.setAffichage("taches")} style={{ position: "absolute", bottom: "15px" }}>voir plus</a>
        </div>
    );
});
/* eslint-disable react-refresh/only-export-components */
import { Flex, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { LienTache } from "../../app/models/taches/LienTache";
import ListeTaches from "../taches-v3/ListeTaches";

interface IMyProps {
    liensTaches: LienTache[] | undefined, setLiensTaches: (arg0: LienTache[] | undefined) => void,
    setActiveKey: (arg0: string) => void,
    actionsDisabeled: boolean
}
const nbTachesAffichees = 2;

export default observer(function ResumeTaches(props: IMyProps) {
    const [hover, setHover] = useState(false);

    return (
        <div onMouseEnter={() => setHover(true)} onMouseLeave={() => setHover(false)}>
            <Flex justify="left" align="center">
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap', color: "black" }}>
                    <div style={hover ? { fontWeight: "bold" } : {}}>{props.liensTaches != undefined ? props.liensTaches.length + " taches associees" : "0 taches associees"}</div>
                </Typography.Title>
            </Flex>
            <div style={{ paddingLeft: "10px", paddingRight: "10px" }}>
                {props.liensTaches != undefined && props.liensTaches.length > 0 ?
                    <ListeTaches
                        liensTaches={props.liensTaches?.slice(-nbTachesAffichees)} setLiensTaches={props.setLiensTaches}
                        handleDetailClick={() => null}
                        handleChangeClick={() => null}
                        coucheMetierId={""}
                        coucheMetier={""}
                        afficherSupprimes={false}
                        actionsDisabeled={props.actionsDisabeled}
                    />
                    : <div>Aucune tache associee</div>
                }
            </div>
            <a onClick={() => props.setActiveKey("7")} style={{ position: "absolute", bottom: "15px" }}>voir plus</a>
        </div>
    );
});
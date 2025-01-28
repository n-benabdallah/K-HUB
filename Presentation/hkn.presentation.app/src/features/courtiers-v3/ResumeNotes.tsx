/* eslint-disable react-refresh/only-export-components */
import { Flex, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { LienNote } from "../../app/models/notes/LienNote";
import ListeNotes from "../notes-v3/ListeNotes";

interface IMyProps { liensNotes: LienNote[], setActiveKey, actionsDisabeled }
const nbNotesAffichees = 3;

export default observer(function ResumeNotes(props: IMyProps) {
    const [hover, setHover] = useState(false);

    return (
        <div onMouseEnter={() => setHover(true)}
            onMouseLeave={() => setHover(false)}
            //style={hover ? { height: '100%', border: "2px solid lightgray", backgroundColor: "#f5f6f7" } : { height: '100%', border: "1px solid lightgray", backgroundColor: "transparent" }}
        >
            <Flex justify="left" align="center">
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap', color: "black" }}>
                    <div style={hover ? { fontWeight: "bold" } : {}}>{props.liensNotes != undefined ? props.liensNotes.length + " notes associees" : "0 notes associees"}</div>
                </Typography.Title>
            </Flex>
            <div style={{ paddingLeft: "10px", paddingRight: "10px" }}>
                {props.liensNotes?.length > 0 ?
                    <ListeNotes liensNotes={props.liensNotes?.slice(-nbNotesAffichees)} actionsDisabeled={props.actionsDisabeled} />
                    : <div>Aucune note associee</div>
                }
            </div>
            <a onClick={() => props.setActiveKey("6")} style={{ position: "absolute", bottom: "15px" }}>voir plus</a>
        </div>
    );
});
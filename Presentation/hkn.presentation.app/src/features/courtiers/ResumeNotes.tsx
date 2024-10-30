/* eslint-disable react-refresh/only-export-components */
import { Flex, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { LienNote } from "../../app/models/notes/LienNote";
import AfficheNote from "../notes/AfficheNote";
import ListeNotes from "../notes/ListeNotes";

interface IMyProps { liensNotes: LienNote[], }

export default observer(function ResumeNotes(props: IMyProps) {
    const [hover, setHover] = useState(false);

    return (
        <div onMouseEnter={() => setHover(true)}
            onMouseLeave={() => setHover(false)}
            style={hover ? { height: '100%', border: "2px solid lightgray", backgroundColor: "#f5f6f7" } : { height: '100%', border: "1px solid lightgray", backgroundColor: "transparent" }}
        >
            <Flex justify="center" align="center" style={{ cursor: "pointer" }}>
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap' }}>
                    <p style={hover ? { fontWeight: "bold" } : {}}>{props.liensNotes != undefined ? props.liensNotes.length + " notes associees" : "0 notes associees"}</p>
                </Typography.Title>
            </Flex>
            <div style={{ paddingLeft: "10px", paddingRight: "10px" }}>
                {props.liensNotes?.length > 0 ?
                    <ListeNotes localLiensNotes={[props.liensNotes[props.liensNotes?.length - 1]]} />
                    : undefined
                }
            </div>
        </div>
    );
});
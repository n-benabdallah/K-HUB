/* eslint-disable react-refresh/only-export-components */
import { Flex, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { AgenceCoordonneesBancaires } from "../../app/models/courtiers/agences/AgenceCoordonneesBancaires";
import { useState } from "react";

interface IMyProps { coordonneesBancaires: AgenceCoordonneesBancaires, }

export default observer(function ResumeAgenceCoordonneesBancaires(props: IMyProps) {
    const [hover, setHover] = useState(false);

    return (
        <div onMouseEnter={() => setHover(true)}
            onMouseLeave={() => setHover(false)}
            //style={hover ? { height: '100%', border: "2px solid lightgray", backgroundColor: "#f5f6f7" } : { height: '100%', border: "1px solid lightgray", backgroundColor: "transparent" }}
        >
            <Flex justify="center" align="center" style={{ height: '100%', cursor: "pointer" }}>
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap' }}>
                    <p style={hover ? { fontWeight: "bold" } : {}}>{props.coordonneesBancaires?.iban != undefined ? (props.coordonneesBancaires?.iban.match(/.{1,4}/g))?.join(' ') : "Non renseigne"}</p>
                </Typography.Title>
            </Flex>
        </div>
    );
});
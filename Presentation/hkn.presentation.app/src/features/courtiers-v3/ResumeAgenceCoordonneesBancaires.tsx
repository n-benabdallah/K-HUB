/* eslint-disable react-refresh/only-export-components */
import { CopyOutlined } from "@ant-design/icons";
import { Flex, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { AgenceCoordonneesBancaires } from "../../app/models/courtiers/agences/AgenceCoordonneesBancaires";

interface IMyProps {
    coordonneesBancaires: AgenceCoordonneesBancaires,
    setActiveKey: (arg0: string) => void
}

export default observer(function ResumeAgenceCoordonneesBancaires(props: IMyProps) {
    const [hover, setHover] = useState(false);

    return (
        <div onMouseEnter={() => setHover(true)} onMouseLeave={() => setHover(false)}>
            <Flex justify="left" align="center" style={{ height: '100%'}}>
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap', color: "black" }}>
                    <div style={hover ? { fontWeight: "bold" } : {}}>{props.coordonneesBancaires?.iban != undefined ? <>{(props.coordonneesBancaires?.iban.match(/.{1,4}/g))?.join(' ')} <CopyOutlined onClick={() => navigator.clipboard.writeText(props.coordonneesBancaires?.iban)} /></> : "Non renseigne"}</div>
                </Typography.Title>
            </Flex>
            <br />
            <a onClick={() => props.setActiveKey("5")} style={{ position: "absolute", bottom: "15px" }}>voir plus</a>
        </div>
    );
});
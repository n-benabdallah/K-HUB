/* eslint-disable react-refresh/only-export-components */
import { Flex, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { Agence } from "../../app/models/courtiers/agences/Agence";
import { useState } from "react";
import { CopyOutlined, HomeOutlined } from "@ant-design/icons";

interface IMyProps { displayAgence: Agence, setActiveKey }

export default observer(function ResumeAgence(props: IMyProps) {
    const [hover, setHover] = useState(false);

    return (
        <div onMouseEnter={() => setHover(true)}
            onMouseLeave={() => setHover(false)}
        >
            <HomeOutlined onClick={() => props.setActiveKey("1")} />
            <Flex justify="left" align="center" style={{ height: '100%'}}>
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap', color: "black" }}>
                    {props.displayAgence?.id} <CopyOutlined onClick={() => navigator.clipboard.writeText(props.displayAgence?.id)} />
                    <div style={hover ? { fontWeight: "bold" } : {}}>{props.displayAgence?.nomCommercial != undefined ? props.displayAgence?.nomCommercial : props.displayAgence?.type + " " + props.displayAgence?.raisonSociale}</div>
                    <div style={hover ? { fontWeight: "bold" } : {}}>{props.displayAgence?.orias != undefined ? <>{props.displayAgence?.orias} <CopyOutlined onClick={() => navigator.clipboard.writeText(props.displayAgence?.orias)} /></>: "Non renseigne"}</div>
                </Typography.Title>
            </Flex>
            <br/>
            <a onClick={() => props.setActiveKey("2")} style={{ position: "absolute", bottom: "15px"}} >voir plus</a>
        </div>
    );
});
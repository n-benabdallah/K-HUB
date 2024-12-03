/* eslint-disable react-refresh/only-export-components */
import { Flex, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { Agence } from "../../app/models/courtiers/agences/Agence";
import { useState } from "react";
import { CopyOutlined } from "@ant-design/icons";

interface IMyProps { displayAgence: Agence, }

export default observer(function ResumeAgence(props: IMyProps) {
    const [hover, setHover] = useState(false);

    return (
        <div onMouseEnter={() => setHover(true)}
            onMouseLeave={() => setHover(false)}
            //style={hover ? { border: "2px solid lightgray", backgroundColor: "#f5f6f7" } : { border: "1px solid lightgray", backgroundColor: "transparent" }}
        >
            <Flex justify="center" align="center" style={{ height: '100%', cursor: "pointer" }}>
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap' }}>
                    {props.displayAgence?.id}<CopyOutlined onClick={() => navigator.clipboard.writeText(props.displayAgence?.id)} />
                    <p style={hover ? { fontWeight: "bold" } : {}}>{props.displayAgence?.nomCommercial != undefined ? props.displayAgence?.type + " " + props.displayAgence?.nomCommercial : props.displayAgence?.type + " " + props.displayAgence?.raisonSociale}</p>
                    <p style={hover ? { fontWeight: "bold" } : {}}>{props.displayAgence?.orias != undefined ? props.displayAgence?.orias : "Non renseigne"}</p>
                </Typography.Title>
            </Flex>
        </div>
    );
});
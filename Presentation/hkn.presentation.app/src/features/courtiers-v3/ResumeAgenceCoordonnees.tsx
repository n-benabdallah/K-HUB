/* eslint-disable react-refresh/only-export-components */
import { Flex, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { Email } from "../../app/models/courtiers/common/Email";
import { Telephone } from "../../app/models/courtiers/common/Telephone";
import { useState } from "react";
import { CopyOutlined } from "@ant-design/icons";

interface IMyProps { email: Email, telephone: Telephone, setAffichage }

export default observer(function ResumeAgenceCoordonnees(props: IMyProps) {
    const [hover, setHover] = useState(false);

    return (
        <div onMouseEnter={() => setHover(true)}
            onMouseLeave={() => setHover(false)}
            //style={hover ? { border: "2px solid lightgray", backgroundColor: "#f5f6f7" } : { border: "1px solid lightgray", backgroundColor: "transparent" }}
        >
            <Flex justify="left" align="center" style={{ height: '100%'}}>
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap' }}>
                    <p style={hover ? { fontWeight: "bold" } : {}}>{props.email?.adresseMail != undefined ? <>{props.email?.adresseMail} <CopyOutlined onClick={() => navigator.clipboard.writeText(props.email?.adresseMail)} /></> : "Non renseigne"} </p>
                    <p style={hover ? { fontWeight: "bold" } : {}}>{props.telephone?.numeroTelephone != undefined ? <>{props.telephone?.numeroTelephone} <CopyOutlined onClick={() => navigator.clipboard.writeText(props.telephone?.numeroTelephone)} /></> : "Non renseigne"}</p>
                </Typography.Title>
            </Flex>
            <br />
            <a onClick={() => props.setAffichage("coordonnees")} style={{ position: "absolute", bottom: "15px" }} >voir plus</a>
        </div>
    );
});
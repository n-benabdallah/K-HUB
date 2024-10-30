/* eslint-disable react-refresh/only-export-components */
import { Flex, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { Email } from "../../app/models/courtiers/common/Email";
import { Telephone } from "../../app/models/courtiers/common/Telephone";
import { useState } from "react";

interface IMyProps { email: Email, telephone: Telephone }

export default observer(function ResumeAgenceCoordonnees(props: IMyProps) {
    const [hover, setHover] = useState(false);

    return (
        <div onMouseEnter={() => setHover(true)}
            onMouseLeave={() => setHover(false)}
            style={hover ? { border: "2px solid lightgray", backgroundColor: "#f5f6f7" } : { border: "1px solid lightgray", backgroundColor: "transparent" }}
        >
            <Flex justify="center" align="center" style={{ height: '100%', cursor: "pointer" }}>
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap' }}>
                    <p style={hover ? { fontWeight: "bold" } : {}}>Email : {props.email?.adresseMail != undefined ? props.email?.adresseMail+" ("+props.email?.fonction+" )" : "Non renseigne"} </p>
                    <p style={hover ? { fontWeight: "bold" } : {}}>Telephone : {props.telephone?.numeroTelephone != undefined ? props.telephone?.numeroTelephone + " (" + props.telephone?.fonction + " )" : "Non renseigne"}</p>
                </Typography.Title>
            </Flex>
        </div>
    );
});
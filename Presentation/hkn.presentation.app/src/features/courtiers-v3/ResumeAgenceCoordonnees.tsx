/* eslint-disable react-refresh/only-export-components */
import { CopyOutlined } from "@ant-design/icons";
import { Flex, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { AgenceEmail } from "../../app/models/courtiers/agences/AgenceEmail";
import { AgenceTelephone } from "../../app/models/courtiers/agences/AgenceTelephone";

interface IMyProps {
    email: AgenceEmail,
    telephone: AgenceTelephone,
    setActiveKey: (arg0: string) => void
}

export default observer(function ResumeAgenceCoordonnees(props: IMyProps) {
    const [hover, setHover] = useState(false);

    return (
        <div onMouseEnter={() => setHover(true)} onMouseLeave={() => setHover(false)}>
            <Flex justify="left" align="center" style={{ height: '100%'}}>
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap', color: "black" }}>
                    <div style={hover ? { fontWeight: "bold" } : {}}>
                        {props.email?.adresseMail != undefined ?
                            <>
                                {props.email?.adresseMail}
                                <CopyOutlined onClick={() => navigator.clipboard.writeText(props.email?.adresseMail == undefined ? "" : props.email?.adresseMail)} />
                            </>
                            : "Non renseigne"
                        }
                    </div>
                    <div style={hover ? { fontWeight: "bold" } : {}}>
                        {props.telephone?.numeroTelephone != undefined ?
                            <>
                                {props.telephone?.numeroTelephone}
                                <CopyOutlined onClick={() => navigator.clipboard.writeText(props.telephone?.numeroTelephone == undefined ? "" : props.telephone?.numeroTelephone)} />
                            </>
                            : "Non renseigne"
                        }
                    </div>
                </Typography.Title>
            </Flex>
            <br />
            <a onClick={() => props.setActiveKey("4")} style={{ position: "absolute", bottom: "15px" }} >voir plus</a>
        </div>
    );
});
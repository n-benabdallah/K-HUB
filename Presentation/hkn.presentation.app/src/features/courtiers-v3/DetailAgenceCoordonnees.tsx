/* eslint-disable react-refresh/only-export-components */
import { Card, Col, Flex, Row, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { Email } from "../../app/models/courtiers/common/Email";
import { Telephone } from "../../app/models/courtiers/common/Telephone";
import { useState } from "react";
import DetailAgenceEmails from "./DetailAgenceEmails";
import DetailAgenceTelephones from "./DetailAgenceTelephones";

interface IMyProps { agenceId: string, emails: Email[], setEmails, telephones: Telephone[], setTelephones }

export default observer(function DetailAgenceCoordonnees(props: IMyProps) {
    const [hover, setHover] = useState(false);

    return (
        <Flex justify="center" align="top" style={{marginTop:"10px"}}>
            <Col span={12}>
                <Card style={{ marginLeft: "10px", marginRight: "5px", border: "1px solid #0568b4", borderRadius: "0px" }}>                    
                    <DetailAgenceEmails agenceId={props.agenceId} emails={props.emails} setEmails={props.setEmails} />                   
                </Card>
            </Col>
            <Col span={12} >
                <Card style={{ marginLeft: "5px", marginRight: "10px", border: "1px solid #0568b4", borderRadius: "0px" }} >
                    <DetailAgenceTelephones agenceId={props.agenceId} telephones={props.telephones} setTelephones={props.setTelephones} />
                </Card>
            </Col>
        </Flex>
    );
});
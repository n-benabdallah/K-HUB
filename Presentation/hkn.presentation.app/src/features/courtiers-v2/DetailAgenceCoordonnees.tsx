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
        <Flex justify="center" align="center">
            <Col span={12}>
                <Card style={{ margin: "10px" }}>
                    <Col span={"100%"}>
                        <DetailAgenceEmails agenceId={props.agenceId} emails={props.emails} setEmails={props.setEmails} />
                    </Col>
                </Card>
            </Col>
            <Col span={12} >
                <Card >
                    <DetailAgenceTelephones agenceId={props.agenceId} telephones={props.telephones} setTelephones={props.setTelephones} />
                </Card>
            </Col>
        </Flex>
    );
});
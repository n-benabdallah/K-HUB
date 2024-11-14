/* eslint-disable react-refresh/only-export-components */
import { Col, Flex, Row, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { Email } from "../../app/models/courtiers/common/Email";
import { Telephone } from "../../app/models/courtiers/common/Telephone";
import { useState } from "react";

interface IMyProps { emails: Email[], telephones: Telephone[] }

export default observer(function ResumeAgenceCoordonnees(props: IMyProps) {
    const [hover, setHover] = useState(false);

    return (
        <div onMouseEnter={() => setHover(true)}
            onMouseLeave={() => setHover(false)}
            style={{ border: "1px solid lightgray", backgroundColor: "transparent" }}
        >
            <Flex justify="center" align="center" style={{ height: '100%' }}>
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap' }}>
                    <Row justify="center">
                        <Col style={{ border: "solid 1px gray", borderRadius: "10px", margin: "10px", padding: "10px" }}>
                            <ul>
                                <p>Emails :</p>
                                {props.emails?.map(email => (
                                    <li>{email.adresseMail + " (" + email.fonction + " )"}</li>
                                ))}
                            </ul>
                        </Col>
                        <Col style={{ border: "solid 1px gray", borderRadius: "10px", margin: "10px", padding: "10px" }}>
                            <ul>
                                <p>Telephones :</p>
                                {props.telephones?.map(telephone => (
                                    <li>{telephone.numeroTelephone + " (" + telephone.fonction + " )"}</li>
                                ))}
                            </ul>
                        </Col>
                    </Row>
                </Typography.Title>
            </Flex>
        </div>
    );
});
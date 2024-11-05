/* eslint-disable react-refresh/only-export-components */
import { Col, Flex, Row, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { AgenceCoordonneesBancaires } from "../../app/models/courtiers/agences/AgenceCoordonneesBancaires";
import { useState } from "react";

interface IMyProps { coordonneesBancaires: AgenceCoordonneesBancaires[], }

export default observer(function ResumeAgenceCoordonneesBancaires(props: IMyProps) {
    const [hover, setHover] = useState(false);

    return (
        <div onMouseEnter={() => setHover(true)}
            onMouseLeave={() => setHover(false)}
            style={{ height: '100%', border: "1px solid lightgray", backgroundColor: "transparent" }}
        >
            <Flex justify="center" align="center" style={{ height: '100%' }}>
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap' }}>
                    <Row justify="center">
                        {props.coordonneesBancaires?.map(coordonnee => (
                            <Col style={{ border: "solid 1px gray", borderRadius: "10px", margin: "10px", padding: "10px" }}>
                                <p>IBAN : {coordonnee.iban.match(/.{1,4}/g)?.join(' ')}</p>
                                <p>BIC : {coordonnee.bic}</p>
                                <p>Type : {coordonnee.type}</p>
                                <p>Titulaire : {coordonnee.titulaire}</p>
                                <p>Domiciliation : {coordonnee.domiciliation}</p>
                            </Col>
                        ))}
                    </Row>
                </Typography.Title>
            </Flex>
        </div>
    );
});
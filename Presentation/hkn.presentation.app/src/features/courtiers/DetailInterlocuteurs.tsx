/* eslint-disable react-refresh/only-export-components */
import { Col, Flex, Row, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { Interlocuteur } from "../../app/models/courtiers/interlocuteurs/Interlocuteur";
import { useState } from "react";

interface IMyProps { interlocuteurs: Interlocuteur[], representantLegal: Interlocuteur }

export default observer(function ResumeAgenceInterlocuteurs(props: IMyProps) {
    const [hover, setHover] = useState(false);

    return (
        <div onMouseEnter={() => setHover(true)}
            onMouseLeave={() => setHover(false)}
            //style={{ border: "1px solid lightgray", backgroundColor: "transparent" }}
        >
            <Flex justify="center" align="center" style={{ height: '100%'}}>
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap' }}>
                    <Row justify="center">
                        {props.interlocuteurs.map(interlocuteur => (
                            <Col style={{ border: interlocuteur.statut == "Actif" ? "solid 1px" : "dashed 1px", borderColor: interlocuteur.role == "RepresentantLegal" ? 'black' : 'gray', borderRadius: "10px", margin: "10px", padding: "10px", color: interlocuteur.role == "RepresentantLegal" ? "black" : "gray" }}>
                                <p>Nom : { interlocuteur.civilite + " " + interlocuteur.nom }</p>
                                <p>Prenom : { interlocuteur.prenom }</p>
                                <p>Role : { interlocuteur.role }</p>
                                <p>Statut : { interlocuteur.statut }</p>
                            </Col>
                        ))}
                    </Row>
                </Typography.Title>
            </Flex>
        </div>
    );
});
/* eslint-disable react-refresh/only-export-components */
import { Col, Flex, Row, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { Agence } from "../../app/models/courtiers/agences/Agence";
import { AgenceCoordonneesPostales } from "../../app/models/courtiers/agences/AgenceCoordonneesPostales";
import { AgenceEmail } from "../../app/models/courtiers/agences/AgenceEmail";
import { AgenceTelephone } from "../../app/models/courtiers/agences/AgenceTelephone";
import { Interlocuteur } from "../../app/models/courtiers/interlocuteurs/Interlocuteur";

interface IMyProps { displayAgence: Agence, email: AgenceEmail, telephone: AgenceTelephone, adresse: AgenceCoordonneesPostales, dirigeant: Interlocuteur }

export default observer(function DetailAgence(props: IMyProps) {
    const [hover, setHover] = useState(false);

    return (
        <div onMouseEnter={() => { setHover(true); console.log(props.telephone) }}
            onMouseLeave={() => setHover(false)}
            //style={{ border: "1px solid lightgray", backgroundColor: "transparent" }}
        >
            <Flex justify="center" align="center" style={{ height: '100%' }}>
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap' }}>
                    <Row justify="center">
                        <Col /*span={8}*/ style={{ border: "solid 1px gray", borderRadius: "10px", margin: "10px", padding: "10px" }}>
                            <p>Nom commercial : {props.displayAgence?.nomCommercial != undefined ? props.displayAgence?.nomCommercial : "Non renseigne"}</p>
                            <p>Raison sociale : {props.displayAgence?.raisonSociale != undefined ? props.displayAgence?.raisonSociale : "Non renseigne"}</p>
                            <p>Statut : {props.displayAgence?.statut != undefined ? props.displayAgence?.statut : "Non renseigne"}</p>
                            <p>Dirigeant : {props.dirigeant != undefined ? props.dirigeant.nom.toUpperCase() + " " + props.dirigeant.prenom : "Non renseigne"}</p>
                        </Col>
                        <Col style={{ border: "solid 1px gray", borderRadius: "10px", margin: "10px", padding: "10px" }}>
                            <p>Orias : {props.displayAgence?.orias != undefined ? props.displayAgence?.orias : "Non renseigne"}</p>
                            <p>SIREN : {props.displayAgence?.siren != undefined ? (props.displayAgence?.siren.match(/.{1,3}/g))?.join(' ') : "Non renseigne"}</p>
                            <p>Capital social : {props.displayAgence?.capitalSocial != undefined ? props.displayAgence?.capitalSocial : "Non renseigne"}</p>
                            <p>RCS : {props.displayAgence?.rcs != undefined ? props.displayAgence?.rcs : "Non renseigne"}</p>
                        </Col>
                        <Col style={{ border: "solid 1px gray", borderRadius: "10px", margin: "10px", padding: "10px" }}>
                            <p>Adresse : {props.adresse != undefined ? props.adresse.adresse : "Non renseigne"}</p>
                            <p>Email : {props.email != undefined ? props.email.adresseMail : "Non renseigne"}</p>
                            <p>Telephone : {props.telephone != undefined ? props.telephone.numeroTelephone : "Non renseigne"}</p>
                        </Col>
                    </Row>
                </Typography.Title>
            </Flex>
        </div>
    );
});
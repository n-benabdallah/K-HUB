/* eslint-disable react-refresh/only-export-components */
import { Card, Col, Flex, Row } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { Agence } from "../../app/models/courtiers/agences/Agence";
import { AgenceCoordonneesPostales } from "../../app/models/courtiers/agences/AgenceCoordonneesPostales";
import { AgenceEmail } from "../../app/models/courtiers/agences/AgenceEmail";
import { AgenceTelephone } from "../../app/models/courtiers/agences/AgenceTelephone";
import { Interlocuteur } from "../../app/models/courtiers/interlocuteurs/Interlocuteur";
import AgenceDatesCles from "./AgenceDatesCles";
import AgenceInfos from "./AgenceInfos";
import ModifierAgenceInfos from "./ModifierAgenceInfos";


interface IMyProps { agence: Agence, setAgence, coordonneesPostales: AgenceCoordonneesPostales[], setCoordonneesPostales, representantLegal: Interlocuteur, setRepresentantLegal, interlocuteursNoms: string[], interlocuteurs: Interlocuteur[], email: AgenceEmail, telephone: AgenceTelephone }

export default observer(function DetailAgence(props: IMyProps) {
    const [change, setChange] = useState(false);
    const [statut, setStatut] = useState(props.agence?.statut);
    const [raisonSociale, setRaisonSociale] = useState(props.agence?.raisonSociale);
    const [nomCommercial, setNomCommercial] = useState(props.agence?.nomCommercial);
    const [capitalSocial, setCapitalSocial] = useState(props.agence?.capitalSocial);
    const [rcs, setRcs] = useState(props.agence?.rcs);

    const majRender = (agence: Agence) => {
        props.setAgence(agence);
    }

    return (
        <>
            <Flex justify="center" align="top" style={{ marginTop: "10px" }} >        
                <Col span={12}>
                    <Card style={{ marginLeft: "10px", marginRight: "5px", border: "1px solid #0568b4", borderRadius: "0px" }}>
                        <div>
                            {change ?
                                <ModifierAgenceInfos majRender={majRender} agenceId={props.agence?.id} change={change} setChange={setChange} agence={props.agence} interlocuteursNoms={props.interlocuteursNoms} representantLegal={props.representantLegal} setRepresentantLegal={props.setRepresentantLegal} statut={statut} setStatut={setStatut} raisonSociale={raisonSociale} setRaisonSociale={setRaisonSociale} nomCommercial={nomCommercial} setNomCommercial={setNomCommercial} capitalSocial={capitalSocial} setCapitalSocial={setCapitalSocial} rcs={rcs} setRcs={setRcs} coordonneesPostales={props.coordonneesPostales} setCoordonneesPostales={props.setCoordonneesPostales} />
                                : undefined
                            }
                        </div>
                        <AgenceInfos agence={props.agence} coordonneesPostales={props.coordonneesPostales?.find(elem => elem.type == "Defaut")} representantLegal={props.representantLegal} change={change} setChange={setChange} email={props.email} telephone={props.telephone} />
                    </Card>
                </Col>
                <Col span={12} >
                    <Card style={{ marginLeft: "5px", marginRight: "10px", border: "1px solid #0568b4", borderRadius: "0px" }}>
                        <AgenceDatesCles agence={props.agence} />
                    </Card>
                </Col>
            </Flex>
            {/*
                <Row justify="center" style={{ alignItems: "center" }} >
                    <Col span={8}>
                        <Card style={{ margin: "10px" }}>
                            <DetailAgenceEmails agenceId={props.agence?.id} emails={props.emails} setEmails={props.setEmails} />
                        </Card>
                    </Col>
                    <Col span={8} >
                        <Card>
                            <DetailAgenceTelephones agenceId={props.agence?.id} telephones={props.telephones} setTelephones={props.setTelephones} />
                        </Card>
                    </Col>
                    <Col span={8} >
                        <Card style={{ margin: "10px" }}>
                            <DetailAgenceCoordonneesBancaires coordonneesBancaires={props.coordonneesBancaires} setCoordonneesBancaires={props.setCoordonneesBancaires} agenceId={props.agence?.id} />
                        </Card>
                    </Col>
                </Row>*/
            }
            
        </>
    );
});
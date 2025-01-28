/* eslint-disable react-refresh/only-export-components */
import { Col, Flex, Row, Space, Tag, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { AgenceCoordonneesBancaires } from "../../app/models/courtiers/agences/AgenceCoordonneesBancaires";
import { CoordonneesBancairesType } from "../../app/models/courtiers/common/CoordonneesBancairesType";
import { useStore } from "../../app/stores/Store";
import ActionButton from "../composants/ActionButton";
import InfoCopiable from "../composants/InfoCopiable";
import TimerButton from "../composants/TimerButton";
import AjouterAgenceCoordonneesBancaires from "./AjouterAgenceCoordonneesBancaires";

interface IMyProps { coordonneesBancaires: AgenceCoordonneesBancaires[], setCoordonneesBancaires, agenceId: string }

export default observer(function ResumeAgenceCoordonneesBancaires(props: IMyProps) {
    const { agenceCoordonneesBancairesStore } = useStore();
    const { filtrerAgenceCoordonneesBancairesFeature, supprimerAgenceCoordonneesBancairesFeature } = agenceCoordonneesBancairesStore;
    const [boutonAction, setBoutonAction] = useState(false);
    const [boutonActionRemboursement, setBoutonActionRemboursement] = useState(false);

    const [changeCoordonnees, setChangeCoordonnees] = useState(false);
    const [ajoutCoordonnees, setAjoutCoordonnees] = useState(false);
    const [toDelete, setToDelete] = useState(false);
    const [localCoordonnees, setLocalCoordonnees] = useState<AgenceCoordonneesBancaires | undefined>(undefined);

    const [type, setType] = useState<CoordonneesBancairesType>(CoordonneesBancairesType.Defaut);
    const [titulaire, setTitulaire] = useState("");
    const [domiciliation, setDomiciliation] = useState("");
    const [iban, setIban] = useState("");
    const [bic, setBic] = useState("");

    const handleCancel = () => {
        setToDelete(false);
        setAjoutCoordonnees(false);
        setChangeCoordonnees(false);
    };

    const handleChangeClick = (coordonnee) => {
        setLocalCoordonnees(coordonnee);
        setType(coordonnee?.type);
        setIban(coordonnee?.iban);
        setBic(coordonnee?.bic);
        setTitulaire(coordonnee?.titulaire);
        setDomiciliation(coordonnee?.domiciliation);
        setChangeCoordonnees(true);
    };

    const handleAjoutClick = (type) => {
        setType(type);
        setIban("");
        setBic("");
        setTitulaire("");
        setDomiciliation("");
        setAjoutCoordonnees(true);
    };

    return (
        <Flex justify="left" align="top" >
            <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap', color: "black" }}>

                <AjouterAgenceCoordonneesBancaires setCoordonneesBancaires={props.setCoordonneesBancaires} agenceId={props.agenceId} ajout={ajoutCoordonnees} setAjout={setAjoutCoordonnees} change={changeCoordonnees} setChange={setChangeCoordonnees} coordonneesBancaires={localCoordonnees}
                    type={type} setType={setType} iban={iban} setIban={setIban} bic={bic} setBic={setBic} titulaire={titulaire} setTitulaire={setTitulaire} domiciliation={domiciliation} setDomiciliation={setDomiciliation} />     

                <Row>
                    <Col style={{ marginLeft: "10px", marginRight: "10px", paddingLeft: "10px", paddingRight: "10px", minWidth: "300px" }}>
                        {props.coordonneesBancaires?.filter(e => e.type == "Defaut").length != 0 ?
                            <ActionButton content={"Remplacer RIB"} onClick={() => handleChangeClick(props.coordonneesBancaires?.find(e => e.type == "Defaut"))} size={undefined} />
                            : <ActionButton content={"Ajouter RIB"} onClick={() => handleAjoutClick("Defaut")} size={undefined} />
                        }
                    </Col>
                    <Col style={{ marginLeft: "10px", marginRight: "10px", paddingLeft: "10px", paddingRight: "10px", minWidth: "300px" }}>
                        {props.coordonneesBancaires?.filter(e => e.type == "Remboursement").length != 0 ?
                            <ActionButton content={"Remplacer RIB de remboursement"} onClick={() => handleChangeClick(props.coordonneesBancaires?.find(e => e.type == "Remboursement"))} size={undefined} />
                            : <ActionButton content={"Ajouter RIB de remboursement"} onClick={() => handleAjoutClick("Remboursement")} size={undefined} />
                        }
                    </Col>
                </Row>
                <Row justify="center">
                    {/*<ActionButton content={"Ajouter RIB"} onClick={handleAjoutClick} size={undefined} shape={undefined} />*/}
                    <Col style={{ borderLeft: "solid 1px #0568b4", margin: "10px", padding: "10px", alignContent: "end", minHeight: "200px", minWidth: "300px" }}
                        onMouseOver={() => setBoutonAction(true) } onMouseOut={() => setBoutonAction(false)}>
                        {/*coordonnee.type == "Defaut" ?
                                <div style={{ marginBottom: "10px", position: "absolute", top: "10px" }}><ActionButton content={"Remplacer RIB"} onClick={handleAjoutClick} size={undefined} /></div>
                                : coordonnee.type == "Remboursement" ? 
                                    <div style={{marginBottom : "10px"}}><ActionButton content={"Remplacer RIB de remboursement"} onClick={handleAjoutClick} size={undefined} /></div>
                                    : undefined
                            */}
                        {props.coordonneesBancaires?.filter(e => e.type == "Defaut").length != 0 ?
                            <>
                                <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'space-between' }}>
                                    <div></div>
                                    {boutonAction ?
                                        <Space>
                                            <TimerButton timer={10} whileWaiting={setToDelete} disabled={true} onClick={() =>
                                                supprimerAgenceCoordonneesBancairesFeature(props.agenceId, props.coordonneesBancaires?.find(e => e.type == "Defaut")?.id)
                                                .then(() => {
                                                    filtrerAgenceCoordonneesBancairesFeature(props.agenceId, "agenceId=" + props.agenceId + "&InclureNonActif=false")
                                                    .then(() => {
                                                        props.setCoordonneesBancaires(agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires!);
                                                        handleCancel();
                                                    })
                                                })}
                                            />

                                        </Space>
                                        : undefined
                                    }
                                </Space>
                                <p>{props.coordonneesBancaires?.find(e => e.type == "Defaut")?.titulaire}</p>
                                <p><b>{<InfoCopiable info={props.coordonneesBancaires?.find(e => e.type == "Defaut")?.iban.match(/.{1,4}/g)?.join(' ')} />}</b></p>
                                <p>{<InfoCopiable info={props.coordonneesBancaires?.find(e => e.type == "Defaut")?.bic} />}</p>
                                <p style={{ fontSize: "80%" }}>{props.coordonneesBancaires?.find(e => e.type == "Defaut")?.domiciliation}</p>
                            </>
                            : undefined}
                    </Col>
                    <Col style={{ borderLeft: "solid 1px #0568b4", margin: "10px", padding: "10px", alignContent: "end", minHeight: "200px", minWidth: "300px" }}
                        onMouseOver={() => setBoutonActionRemboursement(true)} onMouseOut={() =>  setBoutonActionRemboursement(false)}>
                        {/*coordonnee.type == "Defaut" ?
                                <div style={{ marginBottom: "10px", position: "absolute", top: "10px" }}><ActionButton content={"Remplacer RIB"} onClick={handleAjoutClick} size={undefined} /></div>
                                : coordonnee.type == "Remboursement" ? 
                                    <div style={{marginBottom : "10px"}}><ActionButton content={"Remplacer RIB de remboursement"} onClick={handleAjoutClick} size={undefined} /></div>
                                    : undefined
                            */}
                        {props.coordonneesBancaires?.filter(e => e.type == "Remboursement").length != 0 ?
                            <>
                                <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'space-between' }}>
                                    <Tag style={{ height: "22px", margin: "8px", display: "inline-flex" }}>Remboursement</Tag>
                                    {boutonActionRemboursement ?
                                        <Space>
                                            <TimerButton timer={10} whileWaiting={setToDelete} disabled={false} onClick={() =>
                                                supprimerAgenceCoordonneesBancairesFeature(props.agenceId, props.coordonneesBancaires?.find(e => e.type == "Remboursement")?.id)
                                                    .then(() => {
                                                        filtrerAgenceCoordonneesBancairesFeature(props.agenceId, "agenceId=" + props.agenceId + "&InclureNonActif=false")
                                                            .then(() => {
                                                                props.setCoordonneesBancaires(agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires!);
                                                                handleCancel();
                                                            })
                                                    })}
                                            />

                                        </Space>
                                        : undefined
                                    }
                                </Space>
                                <p>{props.coordonneesBancaires?.find(e => e.type == "Remboursement")?.titulaire}</p>
                                <p><b>{<InfoCopiable info={props.coordonneesBancaires?.find(e => e.type == "Remboursement")?.iban.match(/.{1,4}/g)?.join(' ')} />}</b></p>
                                <p>{<InfoCopiable info={props.coordonneesBancaires?.find(e => e.type == "Remboursement")?.bic} />}</p>
                                <p style={{ fontSize: "80%" }}>{props.coordonneesBancaires?.find(e => e.type == "Remboursement")?.domiciliation}</p>
                            </>
                            : undefined}
                    </Col>
                    {/*{props.coordonneesBancaires?.map(coordonnee => (*/}
                    {/*    <Col style={{ borderLeft: "solid 1px #0568b4", margin: "10px", padding: "10px", alignContent: "end", minHeight: "200px", minWidth:"300px" }}*/}
                    {/*        onMouseOver={() => coordonnee.type == "Defaut" ? setBoutonAction(true) : setBoutonActionRemboursement(true)} onMouseOut={() => coordonnee.type == "Defaut" ? setBoutonAction(false) : setBoutonActionRemboursement(false)}>*/}
                    {/*        */}{/*coordonnee.type == "Defaut" ?*/}{/*
                    */}{/*            <div style={{ marginBottom: "10px", position: "absolute", top: "10px" }}><ActionButton content={"Remplacer RIB"} onClick={handleAjoutClick} size={undefined} /></div>*/}{/*
                    */}{/*            : coordonnee.type == "Remboursement" ? */}{/*
                    */}{/*                <div style={{marginBottom : "10px"}}><ActionButton content={"Remplacer RIB de remboursement"} onClick={handleAjoutClick} size={undefined} /></div>*/}{/*
                    */}{/*                : undefined*/}{/*
                    */}{/*        */}
                    {/*        <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'space-between' }}>*/}
                    {/*            {coordonnee.type == "Remboursement" ? <Tag style={{ height: "22px", margin: "8px", display: "inline-flex" }}>Remboursement</Tag> : <div></div>}*/}
                    {/*            {(boutonAction && coordonnee.type == "Defaut") || (boutonActionRemboursement && coordonnee.type == "Remboursement") ?*/}
                    {/*                <Space> */}
                    {/*                        <TimerButton timer={10} whileWaiting={setToDelete} disabled={coordonnee.type == "Defaut"} onClick={() =>*/}
                    {/*                            supprimerAgenceCoordonneesBancairesFeature(props.agenceId, coordonnee.id)*/}
                    {/*                            .then(() => {*/}
                    {/*                                filtrerAgenceCoordonneesBancairesFeature(props.agenceId, "agenceId=" + props.agenceId + "&InclureNonActif=false")*/}
                    {/*                                .then(() => {*/}
                    {/*                                    setCoordonneesBancaires(agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires!);*/}
                    {/*                                    handleCancel();*/}
                    {/*                                })*/}
                    {/*                            })}*/}
                    {/*                        />*/}
                                        
                    {/*                </Space>*/}
                    {/*                : undefined*/}
                    {/*            }*/}
                    {/*        </Space>*/}
                    {/*        <p>{coordonnee.titulaire}</p>*/}
                    {/*        <p><b>{<InfoCopiable info={coordonnee.iban.match(/.{1,4}/g)?.join(' ')} />}</b></p>*/}
                    {/*        <p>{<InfoCopiable info={coordonnee.bic} />}</p>*/}
                    {/*        <p style={{ fontSize: "80%" }}>{coordonnee.domiciliation}</p>*/}
                    {/*    </Col>*/}
                    {/*))}*/}
                </Row>
            </Typography.Title>
        </Flex>
    );
});
/* eslint-disable react-refresh/only-export-components */
import { EditOutlined, MinusOutlined, PlusOutlined } from "@ant-design/icons";
import { Button, Flex, Form, List, Space, Tag, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { useEffect, useState } from "react";
import { Interlocuteur } from "../../app/models/courtiers/interlocuteurs/Interlocuteur";
import { useStore } from "../../app/stores/Store";
import TimerButton from "../composants/TimerButton";
import { InterlocuteurEmail } from "../../app/models/courtiers/interlocuteurs/InterlocuteurEmail";
import { InterlocuteurTelephone } from "../../app/models/courtiers/interlocuteurs/InterlocuteurTelephone";

interface IMyProps { agenceId: string, interlocuteurs: Interlocuteur[], setInterlocuteurs, interlocuteurEmails, setInterlocuteurEmails, interlocuteurTelephones, setInterlocuteurTelephones }

export default observer(function ResumeAgenceInterlocuteurs(props: IMyProps) {
    const { interlocuteurStore, interlocuteurEmailStore, interlocuteurTelephoneStore } = useStore();
    const { filtrerInterlocuteurEmailFeature } = interlocuteurEmailStore;
    const { filtrerInterlocuteurTelephoneFeature } = interlocuteurTelephoneStore;
    const { filtrerInterlocuteursFeature, supprimerInterlocuteurFeature } = interlocuteurStore;
    const [hover, setHover] = useState(false);
    const [toDelete, setToDelete] = useState(false);
    const [ajoutInterlocuteur, setAjoutInterlocuteur] = useState(false);
    const [changeInterlocuteur, setChangeInterlocuteur] = useState(false);
    const [localInterlocuteur, setLocalInterlocuteur] = useState(undefined);

    const [adresseInterlocuteur, setAdresseInterlocuteur] = useState("");
    const [libelle, setLibelle] = useState("");
    const [fonction, setFonction] = useState("Supplementaire");


    function majRender(interlocuteurs: Interlocuteur[], interlocuteurEmails: InterlocuteurEmail[], interlocuteurTelephones: InterlocuteurTelephone[]) {
        props.setInterlocuteurs(interlocuteurs);
        props.setInterlocuteurEmails(interlocuteurEmails);
        props.setInterlocuteurTelephones(interlocuteurTelephones);
        //recupererCoordonneesInterlocuteurs(interlocuteurs);
    }

    const handleCancel = () => {
        setToDelete(false);
        setAjoutInterlocuteur(false);
        setChangeInterlocuteur(false);
    };

    const handleChangeClick = (interlocuteur) => {
        setLocalInterlocuteur(interlocuteur);
        setAdresseInterlocuteur(interlocuteur?.adresseMail);
        setLibelle(interlocuteur?.libelle);
        setFonction(interlocuteur?.fonction);
        setChangeInterlocuteur(true);
    };

    const handleAjoutClick = () => {
        setChangeInterlocuteur(false);
        if (ajoutInterlocuteur || changeInterlocuteur) {
            setAjoutInterlocuteur(false);
            setChangeInterlocuteur(false);
        } else {
            const addedFonction = props.interlocuteurs?.length == 0 ? "Defaut" : "Supplementaire";
            setFonction(addedFonction);
            setAdresseInterlocuteur("");
            setLibelle("");
            setAjoutInterlocuteur(true);
        }
    };

    //useEffect(() => {
    //    if (props.interlocuteurs != undefined)
    //        recupererCoordonneesInterlocuteurs(props.interlocuteurs);
    //}, [props.interlocuteurs])

    //const recupererCoordonneesInterlocuteurs = (interlocuteurs: Interlocuteur[]) => {
    //    const intTelephones = [];
    //    const intEmails = [];
        
    //    interlocuteurs.map(interlocuteur => { 
    //        filtrerInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
    //        .then(() => {
    //            if (interlocuteurEmailStore.InterlocuteursEmail != undefined && interlocuteurEmailStore.InterlocuteursEmail.length > 0)
    //                intEmails.push(interlocuteurEmailStore.InterlocuteursEmail[0]);
    //        });
            
    //        filtrerInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
    //        .then(() => {
    //            if (interlocuteurTelephoneStore.InterlocuteursTelephone != undefined && interlocuteurTelephoneStore.InterlocuteursTelephone.length > 0)
    //                intTelephones.push(interlocuteurTelephoneStore.InterlocuteursTelephone[0]);
    //        });
    //    })
    //    setInterlocuteurTelephones(intTelephones);
    //    setInterlocuteurEmails(intEmails);
    //}

    return (
        <div onMouseEnter={() => setHover(true)}
            onMouseLeave={() => setHover(false)}
            //style={{ border: "1px solid lightgray", backgroundColor: "transparent" }}
        >
            <Flex id="flexInterlocuteur" justify="center" align="center" style={{ height: '100%' }}>
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap' }}>
                    <Flex justify="space-between" align="baseline">
                        <div>
                            {ajoutInterlocuteur || changeInterlocuteur ?
                                <AjouterAgenceInterlocuteur majRender={majRender} agenceId={props.agenceId} ajout={ajoutInterlocuteur} setAjout={setAjoutInterlocuteur} change={changeInterlocuteur} setChange={setChangeInterlocuteur} interlocuteur={localInterlocuteur}
                                    fonction={fonction} setFonction={setFonction} numeroInterlocuteur={adresseInterlocuteur} setNumeroInterlocuteur={setAdresseInterlocuteur} libelle={libelle} setLibelle={setLibelle} interlocuteurDefaut={props.interlocuteurs?.length == 0} />
                                : undefined
                            }
                        </div>
                        <Button
                            style={{
                                color: ajoutInterlocuteur || changeInterlocuteur ? "gray" : "green", borderColor: ajoutInterlocuteur || changeInterlocuteur ? "gray" : "green",
                                position: "relative", justifyItems: "right"
                            }}
                            id="button"
                            shape="round"
                            onClick={handleAjoutClick}
                        >
                            {ajoutInterlocuteur || changeInterlocuteur ?
                                <MinusOutlined />
                                : <PlusOutlined />
                            }
                        </Button>
                    </Flex>


                    <List
                        itemLayout="horizontal"
                        dataSource={props.interlocuteurs}
                        style={{ width: document.getElementById("flexInterlocuteur")?.clientWidth }}
                        renderItem={(interlocuteur, index) => (
                            <List.Item key={interlocuteur}>
                                <List.Item.Meta
                                    avatar={interlocuteur.role != "Collaborateur" ? <Tag>{interlocuteur.role}</Tag> : undefined}
                                    title={interlocuteur.civilite + " " + interlocuteur.nom.toUpperCase() + " " + interlocuteur.prenom}
                                    description=<><div>{props.interlocuteurEmails[index]}</div><div>{props.interlocuteurTelephones[index]}</div></>
                                    style={{ display: "flex", justifyContent: "space-between" }}
                                />
                                <Space direction="horizontal" style={{ width: '100%', justifyContent: 'right', alignItems: "baseline" }}>
                                    <div>{interlocuteur.statut != "Actif" ? interlocuteur.statut : undefined}</div>
                                    <Form.Item>
                                        <Button shape="circle" style={{ borderColor: "darkorange", marginLeft: "10px" }} onClick={() => handleChangeClick(interlocuteur)}>
                                            <EditOutlined style={{ color: "darkorange" }} />
                                        </Button>
                                    </Form.Item>
                                    <Form.Item>
                                        <TimerButton timer={10} whileWaiting={setToDelete} disabled={interlocuteur.role == "RepresentantLegal"}
                                            onClick={() => {
                                                const interlocuteurEmails = [];
                                                const interlocuteurTelephones = [];
                                                supprimerInterlocuteurFeature(props.agenceId, interlocuteur.id)
                                                .then(() => {
                                                    filtrerInterlocuteursFeature("AgenceId=" + props.agenceId + "&Statut=Actif")
                                                    .then(() => {
                                                        (interlocuteurStore.Interlocuteurs)?.map(interlocuteur => {
                                                            filtrerInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
                                                            .then(() => {
                                                                if (interlocuteurEmailStore.InterlocuteursEmail != undefined && interlocuteurEmailStore.InterlocuteursEmail.length > 0)
                                                                    interlocuteurEmails.push(interlocuteurEmailStore.InterlocuteursEmail[0].adresseMail);
                                                            });

                                                            filtrerInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
                                                            .then(() => {
                                                                if (interlocuteurTelephoneStore.InterlocuteursTelephone != undefined && interlocuteurTelephoneStore.InterlocuteursTelephone.length > 0)
                                                                    interlocuteurTelephones.push(interlocuteurTelephoneStore.InterlocuteursTelephone[0].numeroTelephone);
                                                            })
                                                        })
                                                    })
                                                    .then(() => {
                                                        majRender(interlocuteurStore.AgencesInterlocuteurs!, interlocuteurEmails, interlocuteurTelephones);
                                                        handleCancel();
                                                    })
                                                })
                                            }}
                                        />
                                    </Form.Item>
                                </Space>
                            </List.Item>
                        )}
                    />
                    {/*<Row justify="center">*/}
                    {/*    {props.interlocuteurs.map(interlocuteur => (*/}
                    {/*        <Col style={{ border: interlocuteur.statut == "Actif" ? "solid 1px" : "dashed 1px", borderColor: interlocuteur.role == "RepresentantLegal" ? 'black' : 'gray', borderRadius: "10px", margin: "10px", padding: "10px", color: interlocuteur.role == "RepresentantLegal" ? "black" : "gray" }}>*/}
                    {/*            <p>Nom : { interlocuteur.civilite + " " + interlocuteur.nom }</p>*/}
                    {/*            <p>Prenom : { interlocuteur.prenom }</p>*/}
                    {/*            <p>Role : { interlocuteur.role }</p>*/}
                    {/*            <p>Statut : { interlocuteur.statut }</p>*/}
                    {/*        </Col>*/}
                    {/*    ))}*/}
                    {/*</Row>*/}
                </Typography.Title>
            </Flex>
        </div>
    );
});
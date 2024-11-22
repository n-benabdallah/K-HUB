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
import AjouterAgenceInterlocuteur from "./AjouterAgenceInterlocuteur";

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
    const [localEmail, setLocalEmail] = useState(undefined);
    const [localTelephone, setLocalTelephone] = useState(undefined);

    const [statut, setStatut] = useState("Actif");
    const [role, setRole] = useState("Collaborateur");
    const [civilite, setCivilite] = useState("Mme");
    const [nom, setNom] = useState("");
    const [prenom, setPrenom] = useState("");
    const [adresseMail, setAdresseMail] = useState("");
    const [numeroTelephone, setNumeroTelephone] = useState("");

    function majRender(interlocuteurs: Interlocuteur[], interlocuteurEmails: InterlocuteurEmail[], interlocuteurTelephones: InterlocuteurTelephone[]) {
        props.setInterlocuteurs(interlocuteurs?.sort((a, b) => a.role == "RepresentantLegal" ? -1 : 1));
        props.setInterlocuteurEmails(interlocuteurEmails);
        props.setInterlocuteurTelephones(interlocuteurTelephones);
        //recupererCoordonneesInterlocuteurs(interlocuteurs);
    }

    const handleCancel = () => {
        setToDelete(false);
        setAjoutInterlocuteur(false);
        setChangeInterlocuteur(false);
    };

    const handleChangeClick = (interlocuteur, index) => {
        setAjoutInterlocuteur(false);
        setCivilite("Mme");
        setNom("");
        setPrenom("");
        setAdresseMail("");
        setNumeroTelephone("");

        setLocalInterlocuteur(interlocuteur);
        setLocalEmail(props.interlocuteurEmails[index]);
        setLocalTelephone(props.interlocuteurTelephones[index]);
        setStatut(interlocuteur?.statut);
        setRole(interlocuteur?.role);
        setCivilite(interlocuteur?.civilite);
        setNom(interlocuteur?.nom);
        setPrenom(interlocuteur?.prenom);
        setAdresseMail(props.interlocuteurEmails[index] != undefined ? props.interlocuteurEmails[index].adresseMail : undefined);
        setNumeroTelephone(props.interlocuteurTelephones[index] != undefined ? props.interlocuteurTelephones[index].numeroTelephone : undefined);
        setChangeInterlocuteur(true);
    };

    const handleAjoutClick = () => {
        setChangeInterlocuteur(false);
        if (ajoutInterlocuteur || changeInterlocuteur) {
            setAjoutInterlocuteur(false);
            setChangeInterlocuteur(false);
        } else {
            const addedRole = props.interlocuteurs?.length == 0 ? "RepresentantLegal" : "Collaborateur";
            setStatut("Actif");
            setRole(addedRole);
            setCivilite("Mme");
            setNom("");
            setPrenom("");
            setAdresseMail("");
            setNumeroTelephone("");
            setAjoutInterlocuteur(true);
        }
    };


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
                                <AjouterAgenceInterlocuteur setInterlocuteurs={props.setInterlocuteurs} setInterlocuteurEmails={props.setInterlocuteurEmails} setInterlocuteurTelephones={props.setInterlocuteurTelephones} agenceId={props.agenceId} ajout={ajoutInterlocuteur} setAjout={setAjoutInterlocuteur} change={changeInterlocuteur} 
                                    setChange={setChangeInterlocuteur} interlocuteur={localInterlocuteur} statut={statut} setStatut={setStatut} role={role} setRole={setRole} civilite={civilite} 
                                    setCivilite={setCivilite} nom={nom} setNom={setNom} prenom={prenom} setPrenom={setPrenom} email={localEmail} adresseMail={adresseMail} setAdresseMail={setAdresseMail}
                                    telephone={localTelephone} numeroTelephone={numeroTelephone} setNumeroTelephone={setNumeroTelephone} representantLegal={props.interlocuteurs?.length == 0} />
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
                                    description=<><div>{props.interlocuteurEmails[index]?.adresseMail}</div><div>{props.interlocuteurTelephones[index]?.numeroTelephone}</div></>
                                    style={{ display: "flex", justifyContent: "space-between" }}
                                />
                                <Space direction="horizontal" style={{ width: '100%', justifyContent: 'right', alignItems: "baseline" }}>
                                    <div>{interlocuteur.statut != "Actif" ? interlocuteur.statut : undefined}</div>
                                    <Form.Item>
                                        <Button shape="circle" style={{ borderColor: "darkorange", marginLeft: "10px" }} onClick={() => handleChangeClick(interlocuteur, index)}>
                                            <EditOutlined style={{ color: "darkorange" }} />
                                        </Button>
                                    </Form.Item>
                                    <Form.Item>
                                        <TimerButton timer={10} whileWaiting={setToDelete} disabled={interlocuteur.role == "RepresentantLegal" && props.interlocuteurs?.length <= 1}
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
                                                                if (interlocuteurEmailStore.InterlocuteursEmail != undefined && interlocuteurEmailStore.InterlocuteursEmail.length > 0) {
                                                                    interlocuteurEmails.push(interlocuteurEmailStore.InterlocuteursEmail[0]);
                                                                    props.setInterlocuteurEmails(interlocuteurEmails);
                                                                }
                                                            })

                                                            filtrerInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
                                                            .then(() => {
                                                                if (interlocuteurTelephoneStore.InterlocuteursTelephone != undefined && interlocuteurTelephoneStore.InterlocuteursTelephone.length > 0) {
                                                                    interlocuteurTelephones.push(interlocuteurTelephoneStore.InterlocuteursTelephone[0]);
                                                                    props.setInterlocuteurTelephones(interlocuteurTelephones);
                                                                }
                                                            })
                                                        })
                                                        props.setInterlocuteurs(interlocuteurStore.Interlocuteurs?.sort((a, b) => a.role == "RepresentantLegal" ? -1 : 1));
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
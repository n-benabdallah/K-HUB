/* eslint-disable react-refresh/only-export-components */
import { EditOutlined, MinusOutlined, PlusOutlined } from "@ant-design/icons";
import { Button, Flex, Form, List, Space, Tag, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { Interlocuteur } from "../../app/models/courtiers/interlocuteurs/Interlocuteur";
import { InterlocuteurEmail } from "../../app/models/courtiers/interlocuteurs/InterlocuteurEmail";
import { InterlocuteurTelephone } from "../../app/models/courtiers/interlocuteurs/InterlocuteurTelephone";
import { useStore } from "../../app/stores/Store";
import TimerButton from "../composants/TimerButton";
import AjouterAgenceInterlocuteur from "./AjouterAgenceInterlocuteur";
import ItemListInvisibleActions from "../composants/ItemListInvisibleActions";
import ActionButton from "../composants/ActionButton";
import InfoCopiable from "../composants/InfoCopiable";

interface IMyProps { agenceId: string, interlocuteurs: Interlocuteur[], setInterlocuteurs }

export default observer(function ResumeAgenceInterlocuteurs(props: IMyProps) {
    const { interlocuteurStore, interlocuteurEmailStore, interlocuteurTelephoneStore } = useStore();
    const { filtrerInterlocuteurEmailFeature } = interlocuteurEmailStore;
    const { filtrerInterlocuteurTelephoneFeature } = interlocuteurTelephoneStore;
    const { filtrerInterlocuteursFeature, supprimerInterlocuteurFeature } = interlocuteurStore;
    const [toDelete, setToDelete] = useState(false);
    const [ajoutInterlocuteur, setAjoutInterlocuteur] = useState(false);
    const [changeInterlocuteur, setChangeInterlocuteur] = useState(false);

    const [localInterlocuteur, setLocalInterlocuteur] = useState(undefined);
    //const [localEmail, setLocalEmail] = useState(undefined);
    //const [localTelephone, setLocalTelephone] = useState(undefined);

    const [statut, setStatut] = useState("Actif");
    const [role, setRole] = useState("Collaborateur");
    const [civilite, setCivilite] = useState("Mme");
    const [nom, setNom] = useState("");
    const [prenom, setPrenom] = useState("");
    const [adresseMail, setAdresseMail] = useState("");
    const [numeroTelephone, setNumeroTelephone] = useState("");

    function majRender(interlocuteurs: Interlocuteur[], interlocuteurEmails: InterlocuteurEmail[], interlocuteurTelephones: InterlocuteurTelephone[]) {
        props.setInterlocuteurs(interlocuteurs?.sort((a, b) => a.role == "RepresentantLegal" ? -1 : 1));
    }

    //const handleCancel = () => {
    //    setToDelete(false);
    //    setAjoutInterlocuteur(false);
    //    setChangeInterlocuteur(false);
    //};

    const handleChangeClick = (interlocuteur, index) => {
        setLocalInterlocuteur(interlocuteur);
        //setLocalEmail(interlocuteur.email);
        //setLocalTelephone(interlocuteur.telephone);

        setStatut(interlocuteur?.statut);
        setRole(interlocuteur?.role);
        setCivilite(interlocuteur?.civilite);
        setNom(interlocuteur?.nom);
        setPrenom(interlocuteur?.prenom);
        setAdresseMail(interlocuteur?.email?.adresseMail);
        setNumeroTelephone(interlocuteur?.telephone?.numeroTelephone);
        setChangeInterlocuteur(true);
    };

    const handleAjoutClick = () => {
        const addedRole = props.interlocuteurs?.length == 0 ? "RepresentantLegal" : "Collaborateur";
        setStatut("Actif");
        setRole(addedRole);
        setCivilite("Mme");
        setNom("");
        setPrenom("");
        setAdresseMail("");
        setNumeroTelephone("");
        setAjoutInterlocuteur(true);
    };


    return (
        <Flex id="flexInterlocuteur" justify="center" align="center" style={{ height: '100%' }}>
            <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap' }}>
                <Flex justify="space-between" align="baseline">
                    <div>
                        {ajoutInterlocuteur || changeInterlocuteur ?
                            <AjouterAgenceInterlocuteur interlocuteurs={props.interlocuteurs} setInterlocuteurs={props.setInterlocuteurs} agenceId={props.agenceId} ajout={ajoutInterlocuteur} setAjout={setAjoutInterlocuteur} change={changeInterlocuteur} 
                                setChange={setChangeInterlocuteur} interlocuteur={localInterlocuteur} setInterlocuteur={setLocalInterlocuteur} statut={statut} setStatut={setStatut} role={role} setRole={setRole} civilite={civilite} 
                                setCivilite={setCivilite} nom={nom} setNom={setNom} prenom={prenom} setPrenom={setPrenom} adresseMail={adresseMail} setAdresseMail={setAdresseMail}
                                numeroTelephone={numeroTelephone} setNumeroTelephone={setNumeroTelephone} representantLegal={props.interlocuteurs?.length == 0} />
                            : undefined
                        }
                    </div>
                    <div style={{ float: "right" }}>
                        <ActionButton content={ajoutInterlocuteur || changeInterlocuteur ? <MinusOutlined /> : <PlusOutlined />} onClick={handleAjoutClick} shape={"round"} size={undefined}/>
                    </div>
                </Flex>
                <List
                    itemLayout="horizontal"
                    dataSource={props.interlocuteurs}
                    style={{ width: document.getElementById("flexInterlocuteur")?.clientWidth }}
                    renderItem={(interlocuteur, index) => (
                        <ItemListInvisibleActions key={index}
                            avatar={interlocuteur.role == "RepresentantLegal" ? <Tag>Repr</Tag> : undefined}
                            titre={<InfoCopiable info={interlocuteur.civilite + " " + interlocuteur.nom.toUpperCase() + " " + interlocuteur.prenom} />}
                            description=<><div>{<InfoCopiable info={interlocuteur.email?.adresseMail} />}</div><div>{<InfoCopiable info={interlocuteur.telephone?.numeroTelephone} />}</div></>
                            
                            action={
                            <Space direction="horizontal" style={{ width: '100%', justifyContent: 'right', alignItems: "baseline" }}>
                                <div>{interlocuteur.statut != "Actif" ? interlocuteur.statut : undefined}</div>
                                <>
                                    <ActionButton content={<EditOutlined />} onClick={() => handleChangeClick(interlocuteur, index)} shape={"circle"} size={undefined} />
                                    <TimerButton timer={10} whileWaiting={setToDelete} disabled={interlocuteur.role == "RepresentantLegal" && props.interlocuteurs?.length <= 1}
                                        onClick={() => {
                                            supprimerInterlocuteurFeature(props.agenceId, interlocuteur.id)
                                            .then(() => {
                                                filtrerInterlocuteursFeature("AgenceId=" + props.agenceId + "&Statut=Actif")
                                                .then(() => {
                                                    (interlocuteurStore.Interlocuteurs)?.map(interlocuteur => {
                                                        filtrerInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
                                                        .then(() => {
                                                            if (interlocuteurEmailStore.InterlocuteursEmail != undefined && interlocuteurEmailStore.InterlocuteursEmail.length > 0) {
                                                                interlocuteur.email = interlocuteurEmailStore.InterlocuteursEmail[0];
                                                            }
                                                        })

                                                        filtrerInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
                                                        .then(() => {
                                                            if (interlocuteurTelephoneStore.InterlocuteursTelephone != undefined && interlocuteurTelephoneStore.InterlocuteursTelephone.length > 0) {
                                                                interlocuteur.telephone = interlocuteurTelephoneStore.InterlocuteursTelephone[0];
                                                            }
                                                        })
                                                    })
                                                    props.setInterlocuteurs(interlocuteurStore.Interlocuteurs?.sort((a, b) => a.role == "RepresentantLegal" ? -1 : 1));
                                                    setToDelete(false);
                                                    //handleCancel();
                                                })
                                            })
                                        }}
                                    />
                                </>
                            </Space>}
                        />
                        //<List.Item key={interlocuteur}>
                        //    <List.Item.Meta
                        //        avatar={interlocuteur.role == "RepresentantLegal" ? <Tag>Repr</Tag> : undefined}
                        //        title={interlocuteur.civilite + " " + interlocuteur.nom.toUpperCase() + " " + interlocuteur.prenom}
                        //        description=<><div>{interlocuteur.email?.adresseMail}</div><div>{interlocuteur.telephone?.numeroTelephone}</div></>
                        //        style={{ display: "flex", justifyContent: "space-between" }}
                        //    />
                        //    <Space direction="horizontal" style={{ width: '100%', justifyContent: 'right', alignItems: "baseline" }}>
                        //        <div>{interlocuteur.statut != "Actif" ? interlocuteur.statut : undefined}</div>
                        //        {boutonAction ?
                        //            <>
                        //                <Form.Item>
                        //                    <Button shape="circle" style={{ borderColor: "darkorange", marginLeft: "10px" }} onClick={() => handleChangeClick(interlocuteur, index)}>
                        //                        <EditOutlined style={{ color: "darkorange" }} />
                        //                    </Button>
                        //                </Form.Item>
                        //                <Form.Item>
                        //                    <TimerButton timer={10} whileWaiting={setToDelete} disabled={interlocuteur.role == "RepresentantLegal" && props.interlocuteurs?.length <= 1}
                        //                        onClick={() => {
                        //                            supprimerInterlocuteurFeature(props.agenceId, interlocuteur.id)
                        //                                .then(() => {
                        //                                    filtrerInterlocuteursFeature("AgenceId=" + props.agenceId + "&Statut=Actif")
                        //                                        .then(() => {
                        //                                            (interlocuteurStore.Interlocuteurs)?.map(interlocuteur => {
                        //                                                filtrerInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
                        //                                                    .then(() => {
                        //                                                        if (interlocuteurEmailStore.InterlocuteursEmail != undefined && interlocuteurEmailStore.InterlocuteursEmail.length > 0) {
                        //                                                            interlocuteur.email = interlocuteurEmailStore.InterlocuteursEmail[0];
                        //                                                        }
                        //                                                    })

                        //                                                filtrerInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
                        //                                                    .then(() => {
                        //                                                        if (interlocuteurTelephoneStore.InterlocuteursTelephone != undefined && interlocuteurTelephoneStore.InterlocuteursTelephone.length > 0) {
                        //                                                            interlocuteur.telephone = interlocuteurTelephoneStore.InterlocuteursTelephone[0];
                        //                                                        }
                        //                                                    })
                        //                                            })
                        //                                            props.setInterlocuteurs(interlocuteurStore.Interlocuteurs?.sort((a, b) => a.role == "RepresentantLegal" ? -1 : 1));
                        //                                            setToDelete(false);
                        //                                            //handleCancel();
                        //                                        })
                        //                                })
                        //                        }}
                        //                    />
                        //                </Form.Item>
                        //            </>
                        //            : undefined
                        //        }
                        //    </Space>
                        //</List.Item>
                    )}
                />
            </Typography.Title>
        </Flex>
    );
});
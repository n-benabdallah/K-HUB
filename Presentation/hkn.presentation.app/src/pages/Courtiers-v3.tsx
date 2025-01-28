/* eslint-disable react-refresh/only-export-components */

import { Badge, Card, Col, ConfigProvider, Row, Tabs } from "antd";
import { observer } from "mobx-react-lite";
import { useEffect, useState } from "react";
import { AgenceCoordonneesBancaires } from "../app/models/courtiers/agences/AgenceCoordonneesBancaires";
import { AgenceCoordonneesPostales } from "../app/models/courtiers/agences/AgenceCoordonneesPostales";
import { Email } from "../app/models/courtiers/common/Email";
import { Telephone } from "../app/models/courtiers/common/Telephone";
import { Interlocuteur } from "../app/models/courtiers/interlocuteurs/Interlocuteur";
import { LienNote } from "../app/models/notes/LienNote";
import { LienTache } from "../app/models/taches/LienTache";
import { useStore } from "../app/stores/Store";
import DetailAgence from "../features/courtiers-v3/DetailAgence";
import DetailAgenceCoordonnees from "../features/courtiers-v3/DetailAgenceCoordonnees";
import DetailAgenceCoordonneesBancaires from "../features/courtiers-v3/DetailAgenceCoordonneesBancaires";
import DetailInterlocuteurs from "../features/courtiers-v3/DetailInterlocuteurs";
import ResumeAgence from "../features/courtiers-v3/ResumeAgence";
import ResumeAgenceCoordonnees from "../features/courtiers-v3/ResumeAgenceCoordonnees";
import ResumeAgenceCoordonneesBancaires from "../features/courtiers-v3/ResumeAgenceCoordonneesBancaires";
import ResumeAgenceInterlocuteurs from "../features/courtiers-v3/ResumeInterlocuteurs";
import ResumeNotes from "../features/courtiers-v3/ResumeNotes";
import ResumeTaches from "../features/courtiers-v3/ResumeTaches";
import Notes from "../features/notes-v3/Notes";
import Taches from "../features/taches-v3/Taches";

interface IMyProps { agenceId: string, }


export default observer(function Courtiers(props: IMyProps) {
    const { agenceStore } = useStore();
    const { recupererAgenceFeature, recupererCompagnieFeature } = agenceStore;
    const [localAgence, setLocalAgence] = useState(agenceStore.Agence);
    const [activeKey, setActiveKey] = useState("1");


    const { agenceEmailStore, agenceTelephoneStore } = useStore();
    const { listerAgenceEmailsFeature } = agenceEmailStore;
    const { listerAgenceTelephonesFeature } = agenceTelephoneStore;
    const [localEmails, setLocalEmails] = useState<Email[] | undefined>(undefined);
    const [localTelephones, setLocalTelephones] = useState<Telephone[] | undefined>(undefined);


    const { filtrerAgenceInterlocuteursFeature } = agenceStore;
    const [localInterlocuteurs, setLocalInterlocuteurs] = useState<Interlocuteur[] | undefined>(undefined);
    const [representantLegal, setRepresentantLegal] = useState<Interlocuteur | undefined>(undefined);


    const { interlocuteurEmailStore, interlocuteurTelephoneStore } = useStore();
    const { filtrerInterlocuteurEmailFeature } = interlocuteurEmailStore;
    const { filtrerInterlocuteurTelephoneFeature } = interlocuteurTelephoneStore;
    //const [interlocuteurEmails, setInterlocuteurEmails] = useState <InterlocuteurEmail[] | undefined>(undefined);
    //const [interlocuteurTelephones, setInterlocuteurTelephones] = useState<InterlocuteurTelephone[] | undefined>(undefined);
    const [interlocuteursNoms, setInterlocuteursNoms] = useState(undefined);


    const { agenceCoordonneesBancairesStore } = useStore();
    const { listerAgenceCoordonneesBancairesFeature } = agenceCoordonneesBancairesStore;
    const [localCoordonneesBancaires, setLocalCoordonneesBancaires] = useState<AgenceCoordonneesBancaires[] | undefined>(undefined);


    const { agenceCoordonneesPostalesStore } = useStore();
    const { listerAgenceCoordonneesPostalesFeature } = agenceCoordonneesPostalesStore;
    const [localCoordonneesPostales, setLocalCoordonneesPostales] = useState<AgenceCoordonneesPostales[] | undefined>(undefined);


    const { noteStore } = useStore();
    const { filtrerNotesFeature } = noteStore;
    const [localLiensNotes, setLocalLiensNotes] = useState<LienNote[] | undefined>(undefined);


    const { tacheStore } = useStore();
    const { filtrerTachesFeature } = tacheStore;
    const [localLiensTaches, setLocalLiensTaches] = useState<LienTache[] | undefined>(undefined);


    useEffect(() => {
        recupererAgenceFeature(props.agenceId)
            .then(() => {
                console.log(agenceStore.Agence);
                setLocalAgence(agenceStore.Agence);
            })

        listerAgenceEmailsFeature(props.agenceId)
            .then(() => {
                console.log(agenceEmailStore.AgencesEmails);
                setLocalEmails(agenceEmailStore.AgencesEmails?.filter(e => !e.estSupprime));
            })

        listerAgenceTelephonesFeature(props.agenceId)
            .then(() => {
                console.log(agenceTelephoneStore.AgencesTelephones);

                setLocalTelephones(agenceTelephoneStore.AgencesTelephones?.filter(e => !e.estSupprime));
            })

        filtrerAgenceInterlocuteursFeature(props.agenceId, "AgenceId=" + props.agenceId + "&Statut=Actif")
            .then(() => {
                console.log(agenceStore.AgenceInterlocuteurs);

                (agenceStore.AgenceInterlocuteurs)?.map(interlocuteur => {
                    if (interlocuteur.role == "RepresentantLegal")
                        setRepresentantLegal(interlocuteur);

                    filtrerInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id + "&fonction=Defaut")
                        .then(() => {
                            if (interlocuteurEmailStore.InterlocuteursEmail != undefined && interlocuteurEmailStore.InterlocuteursEmail.length > 0)
                                interlocuteur.email = interlocuteurEmailStore.InterlocuteursEmail[0];
                        });

                    filtrerInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id + "&fonction=Defaut")
                        .then(() => {
                            if (interlocuteurTelephoneStore.InterlocuteursTelephone != undefined && interlocuteurTelephoneStore.InterlocuteursTelephone.length > 0)
                                interlocuteur.telephone = interlocuteurTelephoneStore.InterlocuteursTelephone[0];
                        })
                })
            })
            .then(() => {
                const noms = [];
                const sortedInterlocuteursList = agenceStore.AgenceInterlocuteurs?.sort((a, b) => a.role == "RepresentantLegal" ? -1 : 1);
                setLocalInterlocuteurs(sortedInterlocuteursList);
                sortedInterlocuteursList?.map(e => (
                    noms.push({ label: e.nom + " " + e.prenom, value: e.id })
                ));
                setInterlocuteursNoms(noms);
            })

        listerAgenceCoordonneesBancairesFeature(props.agenceId)
            .then(() => {
                console.log(agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires);
                setLocalCoordonneesBancaires(agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires?.filter(e => e.estActif && !e.estSupprime));
            })

        listerAgenceCoordonneesPostalesFeature(props.agenceId)
            .then(() => {
                console.log(agenceCoordonneesPostalesStore.AgencesCoordonneesPostales);
                setLocalCoordonneesPostales(agenceCoordonneesPostalesStore.AgencesCoordonneesPostales?.filter(e => e.estActif && !e.estSupprime));
            })

        filtrerNotesFeature("coucheMetierId=" + props.agenceId + "&coucheMetier=Contrat")
            .then(() => {
                console.log("notes")
                noteStore.liensNotes?.map(n => console.log(n.creationDate));
                console.log(noteStore.liensNotes);
                setLocalLiensNotes(noteStore.liensNotes);
            })

        filtrerTachesFeature("coucheMetierId=" + props.agenceId + "&coucheMetier=Contrat")
            .then(() => {
                // TODO : trouver comment trier par creationDate
                console.log("taches")
                tacheStore.liensTaches?.map(t => console.log(t.creationDate));
                //tacheStore.liensTaches?.sort((t1, t2) => t1.creationDate.toISOString > t2.creationDate.toISOString ? -1 : 1);
                console.log(tacheStore.liensTaches);
                setLocalLiensTaches(tacheStore.liensTaches);
            })
    }, [recupererAgenceFeature, listerAgenceEmailsFeature, listerAgenceTelephonesFeature, filtrerAgenceInterlocuteursFeature, listerAgenceCoordonneesBancairesFeature, listerAgenceCoordonneesPostalesFeature, filtrerNotesFeature, filtrerTachesFeature, filtrerInterlocuteurEmailFeature, filtrerInterlocuteurTelephoneFeature])

    const onChange = (key: string) => {
        setActiveKey(key);
    };

    return (
        <ConfigProvider
            theme={{
                token: {
                    borderRadiusLG:0
                },
                components: {
                    Tabs: {
                        cardBg: "white",
                        itemSelectedColor: "white",
                        itemColor: "gray",
                        itemHoverColor: "#0568b4",
                        colorBgContainer: "#0568b4"
                    },
                },
            }}
        >
            <Tabs
            size="large"
            onChange={onChange}
            activeKey={activeKey}
            type="card"
            items={[
                {
                    label: "COURTIER",
                    key: "1",
                    children:
                        <div>
                            <Row>
                                <Col span={24} /*onClick={() => setAffichage("agence")}*/>
                                    <Badge.Ribbon text={localAgence?.statut} color={localAgence?.statut == "Suspendu" ? "orange" : localAgence?.statut == "Radie" ? "red" : "green"}>
                                        <Badge.Ribbon text={localAgence?.type + (localAgence?.type == "Agent" ? " de " + localAgence?.compagnie?.libelle : "")} color="#0568b4" style={{ transform: "translate(0px,40px)" }}>
                                            <Card hoverable={true} style={{ marginBottom: "10px", cursor: "default", border: "2px solid #0568b4", borderRadius: "0px", borderRadius: "0px" }}>
                                                <ResumeAgence displayAgence={localAgence} setActiveKey={setActiveKey} />
                                            </Card>
                                        </Badge.Ribbon>
                                    </Badge.Ribbon>
                                </Col>
                            </Row>
                            <Row>
                                <Col span={8} /*onClick={() => setAffichage("interlocuteurs")}*/>
                                    <Card hoverable={true} style={{ margin: "10px", cursor: "default", border: "2px solid #0568b4", borderRadius: "0px" }}>
                                        <ResumeAgenceInterlocuteurs interlocuteurs={localInterlocuteurs} representantLegal={representantLegal} setActiveKey={setActiveKey} />
                                    </Card>
                                </Col>
                                <Col span={8} /*onClick={() => setAffichage("coordonnees")}*/>
                                    <Card hoverable={true} style={{ margin: "10px", cursor: "default", border: "2px solid #0568b4", borderRadius: "0px" }}>
                                        <ResumeAgenceCoordonnees email={localEmails?.filter(e => e.fonction == "Defaut")[0]} telephone={localTelephones?.filter(e => e.fonction == "Defaut")[0]} setActiveKey={setActiveKey} />
                                    </Card>
                                </Col>
                                <Col span={8} /*onClick={() => setAffichage("coordonneesBancaires")}*/>
                                    <Card hoverable={true} style={{ margin: "10px", height: '89%', cursor: "default", border: "2px solid #0568b4", borderRadius: "0px" }}>
                                        <ResumeAgenceCoordonneesBancaires coordonneesBancaires={localCoordonneesBancaires?.filter(e => e.type == "Defaut")[0]} setActiveKey={setActiveKey} />
                                    </Card>
                                </Col>
                            </Row>                            
                            <Row>
                                <Col span={12} /*onClick={() => setAffichage("notes")}*/>
                                    <Card hoverable={true} style={{ margin: "10px", height: '100%', cursor: "default", border: "2px solid #0568b4", borderRadius:"0px" }}>
                                        <ResumeNotes liensNotes={localLiensNotes} setActiveKey={setActiveKey} actionsDisabeled={true} />
                                    </Card>
                                </Col>
                                <Col span={12} /*onClick={() => setAffichage("taches")}*/>
                                    <Card hoverable={true} style={{ margin: "10px", height: '100%', cursor: "default", border: "2px solid #0568b4", borderRadius:"0px" }}>
                                        <ResumeTaches liensTaches={localLiensTaches} setActiveKey={setActiveKey} actionsDisabeled={true} />
                                    </Card>
                                </Col>
                            </Row>
                        </div>
                },
                {
                    label: "INFORMATIONS",
                    key: "2",
                    children:
                        <div>
                            <Row>
                                <Col span={24} /*onClick={() => setAffichage("all")}*/>
                                    <Badge.Ribbon text={localAgence?.statut} color={localAgence?.statut == "Suspendu" ? "orange" : localAgence?.statut == "Radie" ? "red" : "green"}>
                                        <Badge.Ribbon text={localAgence?.type + (localAgence?.type == "Agent" ? " de " + localAgence?.compagnie?.libelle : "")} color="#0568b4" style={{ transform: "translate(0px,40px)" }}>
                                            <Card hoverable={true} style={{ marginBottom: "10px", cursor: "default", border: "2px solid #0568b4", borderRadius: "0px" }}>
                                                <ResumeAgence displayAgence={localAgence} setActiveKey={setActiveKey} />
                                            </Card>
                                        </Badge.Ribbon>
                                    </Badge.Ribbon>
                                </Col>
                            </Row>
                            <Row>
                                <Col span={24}>
                                    {/*<DetailAgence displayAgence={localAgence} email={localEmails?.filter(e => e.fonction == "Defaut")[0]} telephone={localTelephones?.filter(e => e.fonction == "Defaut")[0]} adresse={localCoordonneesPostales?.filter(e => e.type == "Defaut")[0]} dirigeant={representantLegal} />*/}
                                    <DetailAgence agence={localAgence} setAgence={setLocalAgence} coordonneesPostales={localCoordonneesPostales} setCoordonneesPostales={setLocalCoordonneesPostales} representantLegal={representantLegal} setRepresentantLegal={setRepresentantLegal} interlocuteursNoms={interlocuteursNoms} interlocuteurs={localInterlocuteurs} email={localEmails?.filter(e => e.fonction == "Defaut")[0]} setEmails={setLocalEmails} telephone={localTelephones?.filter(e => e.fonction == "Defaut")[0]} setTelephones={setLocalTelephones} coordonneesBancaires={localCoordonneesBancaires} setCoordonneesBancaires={setLocalCoordonneesBancaires} />
                                </Col>
                            </Row>
                        </div>
                },
                {
                    label: "INTERLOCUTEURS (" + (localInterlocuteurs != undefined ? localInterlocuteurs?.length : "0") + ")",
                    key: "3",
                    children:
                        <div>
                            <Row>
                                <Col span={24} /*onClick={() => setAffichage("all")}*/>
                                    <Badge.Ribbon text={localAgence?.statut} color={localAgence?.statut == "Suspendu" ? "orange" : localAgence?.statut == "Radie" ? "red" : "green"}>
                                        <Badge.Ribbon text={localAgence?.type + (localAgence?.type == "Agent" ? " de " + localAgence?.compagnie?.libelle : "")} color="#0568b4" style={{ transform: "translate(0px,40px)" }}>
                                            <Card hoverable={true} style={{ marginBottom: "10px", cursor: "default", border: "2px solid #0568b4", borderRadius: "0px" }}>
                                                <ResumeAgence displayAgence={localAgence} setActiveKey={setActiveKey} />
                                            </Card>
                                        </Badge.Ribbon>
                                    </Badge.Ribbon>
                                </Col>
                            </Row>
                            <Row>
                                <Col span={24}>
                                    <Card style={{ margin: "10px", border: "1px solid #0568b4", borderRadius: "0px" }}>
                                        <DetailInterlocuteurs agenceId={localAgence?.id} interlocuteurs={localInterlocuteurs} setInterlocuteurs={setLocalInterlocuteurs} />
                                    </Card>
                                </Col >
                            </Row>
                        </div>
                },
                {
                    label: "CONTACT",
                    key: "4",
                    children:
                        <div>
                            <Row>
                                <Col span={24} /*onClick={() => setAffichage("all")}*/>
                                    <Badge.Ribbon text={localAgence?.statut} color={localAgence?.statut == "Suspendu" ? "orange" : localAgence?.statut == "Radie" ? "red" : "green"}>
                                        <Badge.Ribbon text={localAgence?.type + (localAgence?.type == "Agent" ? " de " + localAgence?.compagnie?.libelle : "")} color="#0568b4" style={{ transform: "translate(0px,40px)" }}>
                                            <Card hoverable={true} style={{ marginBottom: "10px", cursor: "default", border: "2px solid #0568b4", borderRadius: "0px" }}>
                                                <ResumeAgence displayAgence={localAgence} setActiveKey={setActiveKey} />
                                            </Card>
                                        </Badge.Ribbon>
                                    </Badge.Ribbon>
                                </Col>
                            </Row>
                            <Row>
                                <Col span={24}>
                                    <DetailAgenceCoordonnees agenceId={localAgence?.id} emails={localEmails} setEmails={setLocalEmails} telephones={localTelephones} setTelephones={setLocalTelephones} />
                                </Col>
                            </Row>
                        </div>
                },
                {
                    label: "COORDONNEES BANCAIRES (" + (localCoordonneesBancaires != undefined ? localCoordonneesBancaires?.length : "0") + ")",
                    key: "5",
                    children:
                        <div>
                            <Row>
                                <Col span={24} /*onClick={() => setAffichage("all")}*/>
                                    <Badge.Ribbon text={localAgence?.statut} color={localAgence?.statut == "Suspendu" ? "orange" : localAgence?.statut == "Radie" ? "red" : "green"}>
                                        <Badge.Ribbon text={localAgence?.type + (localAgence?.type == "Agent" ? " de " + localAgence?.compagnie?.libelle : "")} color="#0568b4" style={{ transform: "translate(0px,40px)" }}>
                                            <Card hoverable={true} style={{ marginBottom: "10px", cursor: "default", border: "2px solid #0568b4", borderRadius: "0px" }}>
                                                <ResumeAgence displayAgence={localAgence} setActiveKey={setActiveKey} />
                                            </Card>
                                        </Badge.Ribbon>
                                    </Badge.Ribbon>
                                </Col>
                            </Row>
                            <Row>
                                <Col span={24}>
                                    <Card style={{ margin: "10px", border: "1px solid #0568b4", borderRadius: "0px" }}>
                                        <DetailAgenceCoordonneesBancaires coordonneesBancaires={localCoordonneesBancaires} setCoordonneesBancaires={setLocalCoordonneesBancaires} agenceId={localAgence?.id}/>
                                    </Card>
                                </Col>
                            </Row>
                        </div>
                },
                {
                    label: "NOTES (" + (localLiensNotes != undefined ? localLiensNotes?.length : "0") + ")",
                    key: "6",
                    children:
                        <div>
                            <Row>
                                <Col span={24} /*onClick={() => setAffichage("all")}*/>
                                    <Badge.Ribbon text={localAgence?.statut} color={localAgence?.statut == "Suspendu" ? "orange" : localAgence?.statut == "Radie" ? "red" : "green"}>
                                        <Badge.Ribbon text={localAgence?.type + (localAgence?.type == "Agent" ? " de " + localAgence?.compagnie?.libelle : "")} color="#0568b4" style={{ transform: "translate(0px,40px)" }}>
                                            <Card hoverable={true} style={{ marginBottom: "10px", cursor: "default", border: "2px solid #0568b4", borderRadius: "0px" }}>
                                                <ResumeAgence displayAgence={localAgence} setActiveKey={setActiveKey} />
                                            </Card>
                                        </Badge.Ribbon>
                                    </Badge.Ribbon>
                                </Col>
                            </Row>
                            <Row>
                                <Col span={24}>
                                    <Card style={{ margin: "10px", border: "1px solid #0568b4", borderRadius: "0px", height: '100%' }}>
                                        <Notes coucheMetier={"Contrat"} coucheMetierId={localAgence?.id} />
                                    </Card>
                                </Col >
                            </Row>
                        </div>
                },
                {
                    label: "TACHES (" + (localLiensTaches != undefined ? localLiensTaches?.length : "0") + ")",
                    key: "7",
                    children:
                        <div>
                            <Row>
                                <Col span={24} /*onClick={() => setAffichage("all")}*/>
                                    <Badge.Ribbon text={localAgence?.statut} color={localAgence?.statut == "Suspendu" ? "orange" : localAgence?.statut == "Radie" ? "red" : "green"}>
                                        <Badge.Ribbon text={localAgence?.type + (localAgence?.type == "Agent" ? " de " + localAgence?.compagnie?.libelle : "")} color="#0568b4" style={{ transform: "translate(0px,40px)" }}>
                                            <Card hoverable={true} style={{ marginBottom: "10px", cursor: "default", border: "2px solid #0568b4", borderRadius: "0px" }}>
                                                <ResumeAgence displayAgence={localAgence} setActiveKey={setActiveKey} />
                                            </Card>
                                        </Badge.Ribbon>
                                    </Badge.Ribbon>
                                </Col>
                            </Row>
                            <Row>
                                <Col span={24} >
                                    <Card style={{ margin: "10px", border: "1px solid #0568b4", borderRadius: "0px", height: '100%' }}>
                                        <Taches coucheMetier={"Contrat"} coucheMetierId={localAgence?.id} />
                                    </Card>
                                </Col >
                            </Row>
                        </div>
                },
            ]}
            />
            </ConfigProvider>
    );
});
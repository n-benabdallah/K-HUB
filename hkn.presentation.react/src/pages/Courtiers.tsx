/* eslint-disable react-refresh/only-export-components */

import { Badge, Card, Col, ConfigProvider, Row, Tabs } from "antd";
import { observer } from "mobx-react-lite";
import { useEffect, useState } from "react";
import { AgenceCoordonneesBancaires } from "../app/models/courtiers/agences/AgenceCoordonneesBancaires";
import { AgenceCoordonneesPostales } from "../app/models/courtiers/agences/AgenceCoordonneesPostales";
import { AgenceEmail } from "../app/models/courtiers/agences/AgenceEmail";
import { AgenceStatutEnum } from "../app/models/courtiers/agences/AgenceStatutEnum";
import { AgenceTelephone } from "../app/models/courtiers/agences/AgenceTelephone";
import { AgenceTypeEnum } from "../app/models/courtiers/agences/AgenceTypeEnum";
import { CoordonneesBancairesTypeEnum } from "../app/models/courtiers/common/CoordonneesBancairesTypeEnum";
import { EmailFonctionEnum } from "../app/models/courtiers/common/EmailFonctionEnum";
import { colorsEnum } from "../app/models/courtiers/common/GlobalTheme";
import { TelephoneFonctionEnum } from "../app/models/courtiers/common/TelephoneFonctionEnum";
import { FiltrerInterlocuteurCommand, Interlocuteur } from "../app/models/courtiers/interlocuteurs/Interlocuteur";
import { FiltrerInterlocuteurEmailCommand } from "../app/models/courtiers/interlocuteurs/InterlocuteurEmail";
import { InterlocuteurRoleEnum } from "../app/models/courtiers/interlocuteurs/InterlocuteurRoleEnum";
import { FiltrerInterlocuteurTelephoneCommand } from "../app/models/courtiers/interlocuteurs/InterlocuteurTelephone";
import { FiltrerLienNoteCommand, LienNote } from "../app/models/notes/LienNote";
import { LienNoteCoucheMetierEnum } from "../app/models/notes/LienNoteCoucheMetierEnum";
import { FiltrerLienTacheCommand, LienTache } from "../app/models/taches/LienTache";
import { LienTacheCoucheMetierEnum } from "../app/models/taches/LienTacheCoucheMetierEnum";
import { useStore } from "../app/stores/Store";
import ReturnDiv from "../features/composants/ReturnDiv";
import DetailAgence from "../features/courtiers/DetailAgence";
import DetailAgenceCoordonnees from "../features/courtiers/DetailAgenceCoordonnees";
import DetailAgenceCoordonneesBancaires from "../features/courtiers/DetailAgenceCoordonneesBancaires";
import DetailInterlocuteurs from "../features/courtiers/DetailInterlocuteurs";
import ResumeAgence from "../features/courtiers/ResumeAgence";
import ResumeAgenceCoordonnees from "../features/courtiers/ResumeAgenceCoordonnees";
import ResumeAgenceCoordonneesBancaires from "../features/courtiers/ResumeAgenceCoordonneesBancaires";
import ResumeAgenceInterlocuteurs from "../features/courtiers/ResumeInterlocuteurs";
import ResumeNotes from "../features/courtiers/ResumeNotes";
import ResumeTaches from "../features/courtiers/ResumeTaches";
import Notes from "../features/notes/Notes";
import Taches from "../features/taches/Taches";

interface IMyProps {
    agenceId: string
}

// TODO : implementer avec les routes
// Arborescence : pages/courtiers/{id} => recapCourtier

export default observer(function Courtiers(props: IMyProps) {
    const { agenceStore } = useStore();
    const { recupererAgenceFeature } = agenceStore;
    const [localAgence, setLocalAgence] = useState(agenceStore.Agence);
    const [activeKey, setActiveKey] = useState("1");


    const { agenceEmailStore, agenceTelephoneStore } = useStore();
    const { listerAgenceEmailsFeature } = agenceEmailStore;
    const { listerAgenceTelephonesFeature } = agenceTelephoneStore;
    const [localEmails, setLocalEmails] = useState<AgenceEmail[]>([]);
    const [localTelephones, setLocalTelephones] = useState<AgenceTelephone[]>([]);


    const { filtrerAgenceInterlocuteursFeature } = agenceStore;
    const [localInterlocuteurs, setLocalInterlocuteurs] = useState<Interlocuteur[]>([]);
    const [representantLegal, setRepresentantLegal] = useState<Interlocuteur | undefined>(undefined);


    const { interlocuteurEmailStore, interlocuteurTelephoneStore } = useStore();
    const { filtrerInterlocuteurEmailFeature } = interlocuteurEmailStore;
    const { filtrerInterlocuteurTelephoneFeature } = interlocuteurTelephoneStore;
    const [interlocuteursNoms, setInterlocuteursNoms] = useState<{ label: string; value: string; }[]>([]);


    const { agenceCoordonneesBancairesStore } = useStore();
    const { listerAgenceCoordonneesBancairesFeature } = agenceCoordonneesBancairesStore;
    const [localCoordonneesBancaires, setLocalCoordonneesBancaires] = useState<AgenceCoordonneesBancaires[]>([]);


    const { agenceCoordonneesPostalesStore } = useStore();
    const { listerAgenceCoordonneesPostalesFeature } = agenceCoordonneesPostalesStore;
    const [localCoordonneesPostales, setLocalCoordonneesPostales] = useState<AgenceCoordonneesPostales[]>([]);


    const { noteStore } = useStore();
    const { filtrerLiensNotesFeature } = noteStore;
    const [localLiensNotes, setLocalLiensNotes] = useState<LienNote[] | undefined>([]);


    const { tacheStore } = useStore();
    const { filtrerLiensTachesFeature } = tacheStore;
    const [localLiensTaches, setLocalLiensTaches] = useState<LienTache[] | undefined>([]);


    useEffect(() => {
        recupererAgenceFeature(props.agenceId)
            .then(() => {
                console.log(agenceStore.Agence);
                setLocalAgence(agenceStore.Agence);
            })

        listerAgenceEmailsFeature(props.agenceId)
            .then(() => {
                console.log(agenceEmailStore.AgencesEmails);
                const mails = agenceEmailStore.AgencesEmails?.filter(e => !e.estSupprime);
                setLocalEmails(mails != undefined ? mails : []);
            })

        listerAgenceTelephonesFeature(props.agenceId)
            .then(() => {
                console.log(agenceTelephoneStore.AgencesTelephones);
                const tels = agenceTelephoneStore.AgencesTelephones?.filter(e => !e.estSupprime);
                setLocalTelephones(tels != undefined ? tels : []);
            })

        const interlocuteurFiltre = new FiltrerInterlocuteurCommand();
        interlocuteurFiltre.agenceId = props.agenceId;
        interlocuteurFiltre.statut = AgenceStatutEnum.Actif;

        filtrerAgenceInterlocuteursFeature(props.agenceId, interlocuteurFiltre)
            .then(() => {
                console.log(agenceStore.AgenceInterlocuteurs);

                (agenceStore.AgenceInterlocuteurs)?.map(interlocuteur => {
                    if (interlocuteur.role == InterlocuteurRoleEnum.RepresentantLegal)
                        setRepresentantLegal(interlocuteur);

                    const interlocuteurEmailFiltre = new FiltrerInterlocuteurEmailCommand();
                    interlocuteurEmailFiltre.interlocuteurId = interlocuteur.id;
                    interlocuteurEmailFiltre.fonction = EmailFonctionEnum.Defaut;
                    filtrerInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, interlocuteurEmailFiltre)
                        .then(() => {
                            if (interlocuteurEmailStore.InterlocuteursEmail != undefined && interlocuteurEmailStore.InterlocuteursEmail.length > 0)
                                interlocuteur.email = interlocuteurEmailStore.InterlocuteursEmail[0];
                        });

                    const interlocuteurTelephoneFiltre = new FiltrerInterlocuteurTelephoneCommand();
                    interlocuteurTelephoneFiltre.interlocuteurId = interlocuteur.id;
                    interlocuteurTelephoneFiltre.fonction = TelephoneFonctionEnum.Defaut;
                    filtrerInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, interlocuteurTelephoneFiltre)
                        .then(() => {
                            if (interlocuteurTelephoneStore.InterlocuteursTelephone != undefined && interlocuteurTelephoneStore.InterlocuteursTelephone.length > 0)
                                interlocuteur.telephone = interlocuteurTelephoneStore.InterlocuteursTelephone[0];
                        })
                })
            })
            .then(() => {
                const sortedIntList = agenceStore.AgenceInterlocuteurs?.sort((a) => a.role == InterlocuteurRoleEnum.RepresentantLegal ? -1 : 1);
                setLocalInterlocuteurs(sortedIntList != undefined ? sortedIntList : []);
            })

        listerAgenceCoordonneesBancairesFeature(props.agenceId)
            .then(() => {
                console.log(agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires);
                const coorBanc = agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires?.filter(e => e.estActif && !e.estSupprime);
                setLocalCoordonneesBancaires(coorBanc != undefined ? coorBanc : []);
            })

        listerAgenceCoordonneesPostalesFeature(props.agenceId)
            .then(() => {
                console.log(agenceCoordonneesPostalesStore.AgencesCoordonneesPostales);
                const coorPost = agenceCoordonneesPostalesStore.AgencesCoordonneesPostales?.filter(e => e.estActif && !e.estSupprime);
                setLocalCoordonneesPostales(coorPost != undefined ? coorPost : []);
            })

        const noteFiltre = new FiltrerLienNoteCommand();
        noteFiltre.coucheMetierId = props.agenceId;
        noteFiltre.coucheMetier = LienNoteCoucheMetierEnum.Contrat;
        filtrerLiensNotesFeature(noteFiltre)
            .then(() => {
                console.log("notes")
                noteStore.liensNotes?.map(n => console.log(n.creationDate));
                console.log(noteStore.liensNotes);
                setLocalLiensNotes(noteStore.liensNotes);
            })

        const tacheFiltre = new FiltrerLienTacheCommand();
        tacheFiltre.coucheMetierId = props.agenceId;
        tacheFiltre.coucheMetier = LienTacheCoucheMetierEnum.Contrat;
        filtrerLiensTachesFeature(tacheFiltre)
            .then(() => {
                // TODO : trouver comment trier par creationDate
                console.log("taches")
                tacheStore.liensTaches?.map(t => console.log(t.creationDate));
                //tacheStore.liensTaches?.sort((t1, t2) => t1.creationDate.toISOString > t2.creationDate.toISOString ? -1 : 1);
                console.log(tacheStore.liensTaches);
                setLocalLiensTaches(tacheStore.liensTaches);
            })
    }, [recupererAgenceFeature, listerAgenceEmailsFeature, listerAgenceTelephonesFeature, filtrerAgenceInterlocuteursFeature, listerAgenceCoordonneesBancairesFeature, listerAgenceCoordonneesPostalesFeature, filtrerLiensNotesFeature, filtrerLiensTachesFeature, filtrerInterlocuteurEmailFeature, filtrerInterlocuteurTelephoneFeature])

    const onChange = (key: string) => {
        setActiveKey(key);
    };

    return (
        <ReturnDiv
            content={
                <ConfigProvider
                    theme={{
                        token: {
                            borderRadiusLG: 0
                        },
                        components: {
                            Tabs: {
                                cardBg: "white",
                                itemSelectedColor: "white",
                                itemColor: "gray",
                                itemHoverColor: colorsEnum.PrincipalBlue,
                                colorBgContainer: colorsEnum.PrincipalBlue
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
                                            <Col span={24}>
                                                <Badge.Ribbon text={localAgence?.statut} color={localAgence?.statut == AgenceStatutEnum.Suspendu ? "orange" : localAgence?.statut == AgenceStatutEnum.Radie ? "red" : "green"}>
                                                    <Badge.Ribbon text={localAgence?.type + (localAgence?.type == AgenceTypeEnum.Agent ? " de " + localAgence?.compagnie?.libelle : "")} color="#0568b4" style={{ transform: "translate(0px,40px)" }}>
                                                        <Card hoverable={true} style={{ marginBottom: "1%", cursor: "default", border: "2px solid", borderColor: colorsEnum.PrincipalBlue, borderRadius: "0px" }}>
                                                            <ResumeAgence
                                                                displayAgence={localAgence}
                                                                setActiveKey={setActiveKey}
                                                            />
                                                        </Card>
                                                    </Badge.Ribbon>
                                                </Badge.Ribbon>
                                            </Col>
                                        </Row>
                                        <Row>
                                            <Col span={8}>
                                                <Card hoverable={true} style={{ marginBottom: "1%", marginRight: "1%", cursor: "default", border: "2px solid", borderColor: colorsEnum.PrincipalBlue, borderRadius: "0px" }}>
                                                    <ResumeAgenceInterlocuteurs
                                                        interlocuteurs={localInterlocuteurs}
                                                        representantLegal={representantLegal}
                                                        setActiveKey={setActiveKey}
                                                    />
                                                </Card>
                                            </Col>
                                            <Col span={8}>
                                                <Card hoverable={true} style={{ marginBottom: "1%", marginLeft: "1%", marginRight: "1%", cursor: "default", border: "2px solid", borderColor: colorsEnum.PrincipalBlue, borderRadius: "0px" }}>
                                                    <ResumeAgenceCoordonnees
                                                        email={localEmails.filter(e => e.fonction == EmailFonctionEnum.Defaut)[0]}
                                                        telephone={localTelephones?.filter(e => e.fonction == TelephoneFonctionEnum.Defaut)[0]}
                                                        setActiveKey={setActiveKey}
                                                    />
                                                </Card>
                                            </Col>
                                            <Col span={8}>
                                                <Card hoverable={true} style={{ marginBottom: "1%", marginLeft: "1%", height: "96%", cursor: "default", border: "2px solid", borderColor: colorsEnum.PrincipalBlue, borderRadius: "0px" }}>
                                                    <ResumeAgenceCoordonneesBancaires
                                                        coordonneesBancaires={localCoordonneesBancaires?.filter(e => e.type == CoordonneesBancairesTypeEnum.Defaut)[0]}
                                                        setActiveKey={setActiveKey}
                                                    />
                                                </Card>
                                            </Col>
                                        </Row>
                                        <Row>
                                            <Col span={12}>
                                                <Card hoverable={true} style={{ marginTop: "1%", marginRight: "1%", height: '100%', cursor: "default", border: "2px solid", borderColor: colorsEnum.PrincipalBlue, borderRadius: "0px" }}>
                                                    <ResumeNotes
                                                        liensNotes={localLiensNotes} setLiensNotes={setLocalLiensNotes}
                                                        setActiveKey={setActiveKey}
                                                        actionsDisabeled={true}
                                                    />
                                                </Card>
                                            </Col>
                                            <Col span={12}>
                                                <Card hoverable={true} style={{ marginTop: "1%", marginLeft: "1%", height: '100%', cursor: "default", border: "2px solid", borderColor: colorsEnum.PrincipalBlue, borderRadius: "0px" }}>
                                                    <ResumeTaches
                                                        liensTaches={localLiensTaches} setLiensTaches={setLocalLiensTaches}
                                                        setActiveKey={setActiveKey}
                                                        actionsDisabeled={true}
                                                    />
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
                                            <Col span={24}>
                                                <Badge.Ribbon text={localAgence?.statut} color={localAgence?.statut == AgenceStatutEnum.Suspendu ? "orange" : localAgence?.statut == AgenceStatutEnum.Radie ? "red" : "green"}>
                                                    <Badge.Ribbon text={localAgence?.type + (localAgence?.type == AgenceTypeEnum.Agent ? " de " + localAgence?.compagnie?.libelle : "")} color={colorsEnum.PrincipalBlue} style={{ transform: "translate(0px,40px)" }}>
                                                        <Card hoverable={true} style={{ marginBottom: "1%", cursor: "default", border: "2px solid", borderColor: colorsEnum.PrincipalBlue, borderRadius: "0px" }}>
                                                            <ResumeAgence
                                                                displayAgence={localAgence}
                                                                setActiveKey={setActiveKey}
                                                            />
                                                        </Card>
                                                    </Badge.Ribbon>
                                                </Badge.Ribbon>
                                            </Col>
                                        </Row>
                                        <Row>
                                            <Col span={24}>
                                                <DetailAgence
                                                    agence={localAgence} setAgence={setLocalAgence}
                                                    coordonneesPostales={localCoordonneesPostales} setCoordonneesPostales={setLocalCoordonneesPostales}
                                                    representantLegal={representantLegal} setRepresentantLegal={setRepresentantLegal}
                                                    interlocuteurs={localInterlocuteurs}
                                                    interlocuteursNoms={interlocuteursNoms}
                                                    email={localEmails?.filter(e => e.fonction == EmailFonctionEnum.Defaut)[0]}
                                                    telephone={localTelephones?.filter(e => e.fonction == EmailFonctionEnum.Defaut)[0]}
                                                />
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
                                            <Col span={24}>
                                                <Badge.Ribbon text={localAgence?.statut} color={localAgence?.statut == AgenceStatutEnum.Suspendu ? "orange" : localAgence?.statut == AgenceStatutEnum.Radie ? "red" : "green"}>
                                                    <Badge.Ribbon text={localAgence?.type + (localAgence?.type == AgenceTypeEnum.Agent ? " de " + localAgence?.compagnie?.libelle : "")} color={colorsEnum.PrincipalBlue} style={{ transform: "translate(0px,40px)" }}>
                                                        <Card hoverable={true} style={{ marginBottom: "1%", cursor: "default", border: "2px solid", borderColor: colorsEnum.PrincipalBlue, borderRadius: "0px" }}>
                                                            <ResumeAgence
                                                                displayAgence={localAgence}
                                                                setActiveKey={setActiveKey}
                                                            />
                                                        </Card>
                                                    </Badge.Ribbon>
                                                </Badge.Ribbon>
                                            </Col>
                                        </Row>
                                        <Row>
                                            <Col span={24}>
                                                <Card style={{ border: "1px solid", borderColor: colorsEnum.PrincipalBlue, borderRadius: "0px" }}>
                                                    <DetailInterlocuteurs
                                                        agenceId={localAgence == undefined ? "" : localAgence.id}
                                                        interlocuteurs={localInterlocuteurs} setInterlocuteurs={setLocalInterlocuteurs}
                                                    />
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
                                            <Col span={24}>
                                                <Badge.Ribbon text={localAgence?.statut} color={localAgence?.statut == AgenceStatutEnum.Suspendu ? "orange" : localAgence?.statut == AgenceStatutEnum.Radie ? "red" : "green"}>
                                                    <Badge.Ribbon text={localAgence?.type + (localAgence?.type == AgenceTypeEnum.Agent ? " de " + localAgence?.compagnie?.libelle : "")} color={colorsEnum.PrincipalBlue} style={{ transform: "translate(0px,40px)" }}>
                                                        <Card hoverable={true} style={{ marginBottom: "1%", cursor: "default", border: "2px solid", borderColor: colorsEnum.PrincipalBlue, borderRadius: "0px" }}>
                                                            <ResumeAgence
                                                                displayAgence={localAgence}
                                                                setActiveKey={setActiveKey}
                                                            />
                                                        </Card>
                                                    </Badge.Ribbon>
                                                </Badge.Ribbon>
                                            </Col>
                                        </Row>
                                        <Row>
                                            <Col span={24}>
                                                <DetailAgenceCoordonnees
                                                    agenceId={localAgence == undefined ? "" : localAgence.id}
                                                    emails={localEmails} setEmails={setLocalEmails}
                                                    telephones={localTelephones} setTelephones={setLocalTelephones}
                                                />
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
                                            <Col span={24}>
                                                <Badge.Ribbon text={localAgence?.statut} color={localAgence?.statut == AgenceStatutEnum.Suspendu ? "orange" : localAgence?.statut == AgenceStatutEnum.Radie ? "red" : "green"}>
                                                    <Badge.Ribbon text={localAgence?.type + (localAgence?.type == AgenceTypeEnum.Agent ? " de " + localAgence?.compagnie?.libelle : "")} color={colorsEnum.PrincipalBlue} style={{ transform: "translate(0px,40px)" }}>
                                                        <Card hoverable={true} style={{ marginBottom: "1%", cursor: "default", border: "2px solid", borderColor: colorsEnum.PrincipalBlue, borderRadius: "0px" }}>
                                                            <ResumeAgence
                                                                displayAgence={localAgence}
                                                                setActiveKey={setActiveKey}
                                                            />
                                                        </Card>
                                                    </Badge.Ribbon>
                                                </Badge.Ribbon>
                                            </Col>
                                        </Row>
                                        <Row>
                                            <Col span={24}>
                                                <Card style={{ border: "1px solid", borderColor: colorsEnum.PrincipalBlue, borderRadius: "0px" }}>
                                                    <DetailAgenceCoordonneesBancaires
                                                        agenceId={localAgence == undefined ? "" : localAgence.id}
                                                        coordonneesBancaires={localCoordonneesBancaires} setCoordonneesBancaires={setLocalCoordonneesBancaires}
                                                    />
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
                                            <Col span={24}>
                                                <Badge.Ribbon text={localAgence?.statut} color={localAgence?.statut == AgenceStatutEnum.Suspendu ? "orange" : localAgence?.statut == AgenceStatutEnum.Radie ? "red" : "green"}>
                                                    <Badge.Ribbon text={localAgence?.type + (localAgence?.type == AgenceTypeEnum.Agent ? " de " + localAgence?.compagnie?.libelle : "")} color={colorsEnum.PrincipalBlue} style={{ transform: "translate(0px,40px)" }}>
                                                        <Card hoverable={true} style={{ marginBottom: "1%", cursor: "default", border: "2px solid", borderColor: colorsEnum.PrincipalBlue, borderRadius: "0px" }}>
                                                            <ResumeAgence
                                                                displayAgence={localAgence}
                                                                setActiveKey={setActiveKey}
                                                            />
                                                        </Card>
                                                    </Badge.Ribbon>
                                                </Badge.Ribbon>
                                            </Col>
                                        </Row>
                                        <Row>
                                            <Col span={24}>
                                                <Card style={{ border: "1px solid", borderColor: colorsEnum.PrincipalBlue, borderRadius: "0px", height: '100%' }}>
                                                    <Notes
                                                        coucheMetierId={localAgence == undefined ? "" : localAgence.id}
                                                        coucheMetier={"Contrat"}
                                                    />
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
                                            <Col span={24}>
                                                <Badge.Ribbon text={localAgence?.statut} color={localAgence?.statut == AgenceStatutEnum.Suspendu ? "orange" : localAgence?.statut == AgenceStatutEnum.Radie ? "red" : "green"}>
                                                    <Badge.Ribbon text={localAgence?.type + (localAgence?.type == AgenceTypeEnum.Agent ? " de " + localAgence?.compagnie?.libelle : "")} color={colorsEnum.PrincipalBlue} style={{ transform: "translate(0px,40px)" }}>
                                                        <Card hoverable={true} style={{ marginBottom: "1%", cursor: "default", border: "2px solid", borderColor: colorsEnum.PrincipalBlue, borderRadius: "0px" }}>
                                                            <ResumeAgence
                                                                displayAgence={localAgence}
                                                                setActiveKey={setActiveKey}
                                                            />
                                                        </Card>
                                                    </Badge.Ribbon>
                                                </Badge.Ribbon>
                                            </Col>
                                        </Row>
                                        <Row>
                                            <Col span={24} >
                                                <Card style={{ border: "1px solid", borderColor: colorsEnum.PrincipalBlue, borderRadius: "0px", height: '100%' }}>
                                                    <Taches
                                                        coucheMetierId={localAgence == undefined ? "" : localAgence.id}
                                                        coucheMetier={LienTacheCoucheMetierEnum.Contrat}
                                                    />
                                                </Card>
                                            </Col >
                                        </Row>
                                    </div>
                            },
                        ]}
                    />
                </ConfigProvider>
            }
        />
    );
});
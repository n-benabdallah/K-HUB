/* eslint-disable react-refresh/only-export-components */

import { Col, Row } from "antd";
import { observer } from "mobx-react-lite";
import { useEffect, useState } from "react";
import { Email } from "../app/models/courtiers/common/Email";
import { Telephone } from "../app/models/courtiers/common/Telephone";
import { Interlocuteur } from "../app/models/courtiers/interlocuteurs/Interlocuteur";
import { LienNote } from "../app/models/notes/LienNote";
import { LienTache } from "../app/models/taches/LienTache";
import { useStore } from "../app/stores/Store";
import Interlocuteurs from "../features/courtiers-v2/DetailInterlocuteurs";
import ResumeAgence from "../features/courtiers-v2/ResumeAgence";
import ResumeAgenceCoordonnees from "../features/courtiers-v2/ResumeAgenceCoordonnees";
import ResumeAgenceCoordonneesBancaires from "../features/courtiers-v2/ResumeAgenceCoordonneesBancaires";
import ResumeAgenceInterlocuteurs from "../features/courtiers-v2/ResumeInterlocuteurs";
import ResumeNotes from "../features/courtiers-v2/ResumeNotes";
import ResumeTaches from "../features/courtiers-v2/ResumeTaches";
import Notes from "../features/notes/Notes";
import Taches from "../features/taches/Taches";
import AgenceCoordonnees from "../features/courtiers-v2/DetailAgenceCoordonnees";
import Agence from "../features/courtiers-v2/DetailAgence";
import { AgenceCoordonneesBancaires } from "../app/models/courtiers/agences/AgenceCoordonneesBancaires";
import DetailAgenceCoordonneesBancaires from "../features/courtiers-v2/DetailAgenceCoordonneesBancaires";
import DetailAgence from "../features/courtiers-v2/DetailAgence";
import DetailInterlocuteurs from "../features/courtiers-v2/DetailInterlocuteurs";
import DetailAgenceCoordonnees from "../features/courtiers-v2/DetailAgenceCoordonnees";
import { AgenceCoordonneesPostales } from "../app/models/courtiers/agences/AgenceCoordonneesPostales";

interface IMyProps { agenceId: string, }


export default observer(function Courtiers(props: IMyProps) {
    const [affichage, setAffichage] = useState("all");
    const { agenceStore } = useStore();
    const { recupererAgenceFeature } = agenceStore;
    const [localAgence, setLocalAgence] = useState(agenceStore.Agence);


    const { agenceEmailStore, agenceTelephoneStore } = useStore();
    const { listerAgenceEmailsFeature } = agenceEmailStore;
    const { listerAgenceTelephonesFeature } = agenceTelephoneStore;
    const [localEmails, setLocalEmails] = useState<Email[] | undefined>(undefined);
    const [localTelephones, setLocalTelephones] = useState<Telephone[] | undefined>(undefined);


    const { filtrerAgenceInterlocuteursFeature } = agenceStore;
    const [localInterlocuteurs, setLocalInterlocuteurs] = useState<Interlocuteur[] | undefined>(undefined);
    const [representantLegal, setRepresentantLegal] = useState<Interlocuteur | undefined>(undefined);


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
            //const localEmails = agenceEmailStore.AgencesEmails;
            //localEmails?.map(email => email.fonction == "Default" ? setLocalEmail(email) : undefined);
            //if (localEmail == undefined && localEmails != undefined) {
            //    setLocalEmail(localEmails[0]);
            //}
        })

        listerAgenceTelephonesFeature(props.agenceId)
        .then(() => {
            console.log(agenceTelephoneStore.AgencesTelephones);
            
            setLocalTelephones(agenceTelephoneStore.AgencesTelephones?.filter(e => !e.estSupprime));
            //const localTelephones = agenceTelephoneStore.AgencesTelephones;
            //localTelephones?.map(telephone => telephone.fonction == "Default" ? setLocalTelephone(telephone) : undefined);
            //if (localTelephone == undefined && localTelephones != undefined) {
            //    setLocalTelephone(localTelephones[0]);
            //}
        })

        filtrerAgenceInterlocuteursFeature(props.agenceId, "AgenceId=" + props.agenceId)
        .then(() => {
            console.log(agenceStore.AgenceInterlocuteurs);
            setLocalInterlocuteurs(agenceStore.AgenceInterlocuteurs);
            agenceStore.AgenceInterlocuteurs?.map(interlocuteur => interlocuteur.role == "RepresentantLegal" ? setRepresentantLegal(interlocuteur) : undefined);
        })

        listerAgenceCoordonneesBancairesFeature(props.agenceId)
        .then(() => {
            console.log(agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires);
            setLocalCoordonneesBancaires(agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires?.filter(e => e.estActif && !e.estSupprime));
            //const localsCoordonneesBancaires = agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires;
            //if (localsCoordonneesBancaires != undefined) {
            //    if (localsCoordonneesBancaires.length > 1) {
            //        localsCoordonneesBancaires.map(coordonnees => coordonnees.type == "Default" ? setLocalCoordonneesBancaires(coordonnees) : undefined);
            //    }
            //    else {
            //        setLocalCoordonneesBancaires(localsCoordonneesBancaires[0])
            //    }
            //}
        })

        listerAgenceCoordonneesPostalesFeature(props.agenceId)
        .then(() => {
            console.log(agenceCoordonneesPostalesStore.AgencesCoordonneesPostales);
            setLocalCoordonneesPostales(agenceCoordonneesPostalesStore.AgencesCoordonneesPostales?.filter(e => e.estActif && !e.estSupprime));
        })

        filtrerNotesFeature("coucheMetierId="+props.agenceId+"&coucheMetier=Contrat")
        .then(() => {
            console.log("notes")
            noteStore.liensNotes?.map(n => console.log(n.creationDate));
            console.log(noteStore.liensNotes);
            setLocalLiensNotes(noteStore.liensNotes);
        })

        filtrerTachesFeature("coucheMetierId="+props.agenceId+"&coucheMetier=Contrat")
            .then(() => {
            // TODO : trouver comment trier par creationDate
            console.log("taches")
            tacheStore.liensTaches?.map(t => console.log(t.creationDate));
            //tacheStore.liensTaches?.sort((t1, t2) => t1.creationDate.toISOString > t2.creationDate.toISOString ? -1 : 1);
            console.log(tacheStore.liensTaches);
            setLocalLiensTaches(tacheStore.liensTaches);
        })
    }, [recupererAgenceFeature, listerAgenceEmailsFeature, listerAgenceTelephonesFeature,
        filtrerAgenceInterlocuteursFeature, listerAgenceCoordonneesBancairesFeature,
        listerAgenceCoordonneesPostalesFeature, filtrerNotesFeature, filtrerTachesFeature])

    return (
        <div>
            <Row>
                {affichage == "all" ?
                    <Col span={24} onClick={() => setAffichage("agence")}><ResumeAgence displayAgence={localAgence} /></Col>
                    : affichage == "agence" ?
                        <>{/*<Card hoverable={true} style={{ margin: "10px" }}>*/}
                            <Col span={24} onClick={() => setAffichage("all")}><ResumeAgence displayAgence={localAgence} /></Col>
                            <Col span={24}><DetailAgence displayAgence={localAgence} email={localEmails?.filter(e => e.fonction == "Defaut")[0]} telephone={localTelephones?.filter(e => e.fonction == "Defaut")[0]} adresse={localCoordonneesPostales?.filter(e => e.type == "Defaut")[0]} dirigeant={representantLegal} /></Col>
                        </>
                        : <Col span={24} onClick={() => setAffichage("all")}><ResumeAgence displayAgence={localAgence} /></Col>
                }
            </Row>
            <Row>
                {affichage == "all" ?
                    <Col span={24} onClick={() => setAffichage("interlocuteurs")}><ResumeAgenceInterlocuteurs interlocuteurs={localInterlocuteurs} representantLegal={representantLegal} /></Col>
                    : affichage == "interlocuteurs" ?
                        <Col span={24}><DetailInterlocuteurs interlocuteurs={localInterlocuteurs} representantLegal={representantLegal} /></Col >
                        : undefined
                }
            </Row>
            <Row>
                {affichage == "all" ?
                    <>
                        <Col span={12} onClick={() => setAffichage("coordonnees")}><ResumeAgenceCoordonnees email={localEmails?.filter(e => e.fonction == "Defaut")[0]} telephone={localTelephones?.filter(e => e.fonction == "Defaut")[0]} /></Col>
                        <Col span={12} onClick={() => setAffichage("coordonneesBancaires")}><ResumeAgenceCoordonneesBancaires coordonneesBancaires={localCoordonneesBancaires?.filter(e => e.type == "Defaut")[0]} /></Col>
                    </>
                    : affichage == "coordonnees" ?
                        <Col span={24}><DetailAgenceCoordonnees emails={localEmails} telephones={localTelephones} /></Col>
                        : affichage == "coordonneesBancaires" ?
                            <Col span={24}><DetailAgenceCoordonneesBancaires coordonneesBancaires={localCoordonneesBancaires} setCoordonneesBancaires={setLocalCoordonneesBancaires} agenceId={localAgence?.id} /></Col>
                            : undefined
                }
                
            </Row>
            <Row>
                {affichage == "all" ?
                    <>
                        <Col span={12} onClick={() => setAffichage("notes")}><ResumeNotes liensNotes={localLiensNotes} /></Col>
                        <Col span={12} onClick={() => setAffichage("taches")}><ResumeTaches liensTaches={localLiensTaches} /></Col>
                    </>
                    : affichage == "notes" ?
                        <Col span={24} style={{ padding: "10px", border: "1px solid lightgray" }}><Notes coucheMetier={"Contrat"} coucheMetierId={localAgence?.id} /></Col>
                        : affichage == "taches" ?
                            <Col span={24} style={{ padding: "10px", border: "1px solid lightgray" }}> <Taches coucheMetier={"Contrat"} coucheMetierId={localAgence?.id} /></Col>
                            : undefined
                }
            </Row>
        </div>
    );
});
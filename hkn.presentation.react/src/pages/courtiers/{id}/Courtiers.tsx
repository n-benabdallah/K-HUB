/* eslint-disable react-refresh/only-export-components */

import { Tabs } from "antd";
import { observer } from "mobx-react-lite";
import { useEffect, useState } from "react";
import ReturnDiv from "../../../composants/commun/ReturnDiv";
import { AgenceCoordonneesBancaires } from "../../../services/models/courtiers/agences/AgenceCoordonneesBancaires";
import { AgenceStatutEnum } from "../../../services/models/courtiers/agences/AgenceStatutEnum";
import { FiltrerInterlocuteurCommand, Interlocuteur } from "../../../services/models/courtiers/interlocuteurs/Interlocuteur";
import { FiltrerInterlocuteurEmailCommand } from "../../../services/models/courtiers/interlocuteurs/InterlocuteurEmail";
import { InterlocuteurRoleEnum } from "../../../services/models/courtiers/interlocuteurs/InterlocuteurRoleEnum";
import { FiltrerInterlocuteurTelephoneCommand } from "../../../services/models/courtiers/interlocuteurs/InterlocuteurTelephone";
import { FiltrerLienNoteCommand, LienNote } from "../../../services/models/notes/LienNote";
import { LienNoteCoucheMetierEnum } from "../../../services/models/notes/LienNoteCoucheMetierEnum";
import { FiltrerLienTacheCommand, LienTache } from "../../../services/models/taches/LienTache";
import { LienTacheCoucheMetierEnum } from "../../../services/models/taches/LienTacheCoucheMetierEnum";
import { useStore } from "../../../services/stores/Store";
import OngletAgence from "./_onglets/OngletAgence";
import OngletCoordonnees from "./_onglets/OngletCoordonnees";
import OngletCoordonneesBancaires from "./_onglets/OngletCoordonneesBancaires";
import OngletCourtier from "./_onglets/OngletCourtier";
import OngletInterlocuteurs from "./_onglets/OngletInterlocuteurs";
import OngletNotes from "./_onglets/OngletNotes";
import OngletTaches from "./_onglets/OngletTaches";
import { AgenceEmail } from "../../../services/models/courtiers/agences/AgenceEmail";
import { AgenceTelephone } from "../../../services/models/courtiers/agences/AgenceTelephone";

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


    const { filtrerAgenceInterlocuteursFeature } = agenceStore;
    const [localInterlocuteurs, setLocalInterlocuteurs] = useState<Interlocuteur[]>([]);
    const [representantLegal, setRepresentantLegal] = useState<Interlocuteur | undefined>(undefined);


    const { interlocuteurEmailStore, interlocuteurTelephoneStore } = useStore();
    const { filtrerInterlocuteurEmailFeature } = interlocuteurEmailStore;
    const { filtrerInterlocuteurTelephoneFeature } = interlocuteurTelephoneStore;
    const [interlocuteursNoms, setInterlocuteursNoms] = useState<{ label: string; value: string; }[]>([]);

    const { agenceEmailStore, agenceTelephoneStore } = useStore();
    const { listerAgenceEmailsFeature } = agenceEmailStore;
    const { listerAgenceTelephonesFeature } = agenceTelephoneStore;
    const [localEmails, setLocalEmails] = useState<AgenceEmail[]>([]);
    const [localTelephones, setLocalTelephones] = useState<AgenceTelephone[]>([]);

    const { agenceCoordonneesBancairesStore } = useStore();
    const { listerAgenceCoordonneesBancairesFeature } = agenceCoordonneesBancairesStore;
    const [localCoordonneesBancaires, setLocalCoordonneesBancaires] = useState<AgenceCoordonneesBancaires[]>([]);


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
                    //interlocuteurEmailFiltre.fonction = EmailFonctionEnum.Defaut;
                    filtrerInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, interlocuteurEmailFiltre)
                        .then(() => {
                            if (interlocuteurEmailStore.InterlocuteursEmail != undefined && interlocuteurEmailStore.InterlocuteursEmail.length > 0)
                                interlocuteur.email = interlocuteurEmailStore.InterlocuteursEmail[0];
                        });

                    const interlocuteurTelephoneFiltre = new FiltrerInterlocuteurTelephoneCommand();
                    interlocuteurTelephoneFiltre.interlocuteurId = interlocuteur.id;
                    //interlocuteurTelephoneFiltre.fonction = TelephoneFonctionEnum.Defaut;
                    filtrerInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, interlocuteurTelephoneFiltre)
                        .then(() => {
                            if (interlocuteurTelephoneStore.InterlocuteursTelephone != undefined && interlocuteurTelephoneStore.InterlocuteursTelephone.length > 0)
                                interlocuteur.telephone = interlocuteurTelephoneStore.InterlocuteursTelephone[0];
                        })
                })
            })
            .then(() => {
                const noms: { label: string; value: string; }[] = [];
                const sortedIntList = agenceStore.AgenceInterlocuteurs?.sort((a) => a.role == InterlocuteurRoleEnum.RepresentantLegal ? -1 : 1);
                setLocalInterlocuteurs(sortedIntList != undefined ? sortedIntList : []);
                sortedIntList?.map(e => (
                    noms.push({ label: e.nom + " " + e.prenom, value: e.id })
                ));
                setInterlocuteursNoms(noms);
            })

        listerAgenceEmailsFeature(props.agenceId)
            .then(() => {
                console.log(agenceEmailStore.AgencesEmails);
                const mails = agenceEmailStore.AgencesEmails?.filter((e: AgenceEmail) => !e.estSupprime);
                setLocalEmails(mails != undefined ? mails : []);
            })

        listerAgenceTelephonesFeature(props.agenceId)
            .then(() => {
                console.log(agenceTelephoneStore.AgencesTelephones);
                const tels = agenceTelephoneStore.AgencesTelephones?.filter((e: AgenceTelephone) => !e.estSupprime);
                setLocalTelephones(tels != undefined ? tels : []);
            })

        listerAgenceCoordonneesBancairesFeature(props.agenceId)
            .then(() => {
                console.log(agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires);
                const coorBanc = agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires?.filter(e => e.estActif && !e.estSupprime);
                setLocalCoordonneesBancaires(coorBanc != undefined ? coorBanc : []);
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

    }, [recupererAgenceFeature, filtrerAgenceInterlocuteursFeature, listerAgenceCoordonneesBancairesFeature, filtrerLiensNotesFeature, filtrerLiensTachesFeature, filtrerInterlocuteurEmailFeature, filtrerInterlocuteurTelephoneFeature, listerAgenceEmailsFeature, listerAgenceTelephonesFeature])

    const onChange = (key: string) => {
        setActiveKey(key);
    };

    return (
        <ReturnDiv
            content={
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
                                <OngletCourtier
                                    agenceId={props.agenceId}
                                    localAgence={localAgence}
                                    localInterlocuteurs={localInterlocuteurs}
                                    representantLegal={representantLegal}
                                    localEmails={localEmails}
                                    localTelephones={localTelephones}
                                    localCoordonneesBancaires={localCoordonneesBancaires}
                                    localLiensNotes={localLiensNotes} setLocalLiensNotes={setLocalLiensNotes}
                                    localLiensTaches={localLiensTaches} setLocalLiensTaches={setLocalLiensTaches}
                                    setActiveKey={setActiveKey}
                                />
                        },
                        {
                            label: "INFORMATIONS",
                            key: "2",
                            children:
                                <OngletAgence
                                    agenceId={props.agenceId}
                                    localAgence={localAgence} setLocalAgence={setLocalAgence}
                                    localInterlocuteurs={localInterlocuteurs}
                                    representantLegal={representantLegal} setRepresentantLegal={setRepresentantLegal}
                                    interlocuteursNoms={interlocuteursNoms}
                                    setActiveKey={setActiveKey}
                                />
                        },
                        {
                            label: "INTERLOCUTEURS (" + (localInterlocuteurs != undefined ? localInterlocuteurs?.length : "0") + ")",
                            key: "3",
                            children:
                                <OngletInterlocuteurs
                                    localAgence={localAgence}
                                    localInterlocuteurs={localInterlocuteurs} setLocalInterlocuteurs={setLocalInterlocuteurs}
                                    setActiveKey={setActiveKey}
                                />
                        },
                        {
                            label: "CONTACT",
                            key: "4",
                            children:
                                <OngletCoordonnees
                                    agenceId={props.agenceId}
                                    localAgence={localAgence} setLocalAgence={setLocalAgence}
                                    localEmails={localEmails} setLocalEmails={setLocalEmails}
                                    localTelephones={localTelephones} setLocalTelephones={setLocalTelephones}
                                    setActiveKey={setActiveKey}
                                />
                        },
                        {
                            label: "COORDONNEES BANCAIRES (" + (localCoordonneesBancaires != undefined ? localCoordonneesBancaires?.length : "0") + ")",
                            key: "5",
                            children:
                                <OngletCoordonneesBancaires
                                    agenceId={props.agenceId}
                                    localAgence={localAgence}
                                    localCoordonneesBancaires={localCoordonneesBancaires} setLocalCoordonneesBancaires={setLocalCoordonneesBancaires}
                                    setActiveKey={setActiveKey}
                                />
                        },
                        {
                            label: "NOTES (" + (localLiensNotes != undefined ? localLiensNotes?.length : "0") + ")",
                            key: "6",
                            children:
                                <OngletNotes
                                    localAgence={localAgence} setLocalAgence={setLocalAgence}
                                    setActiveKey={setActiveKey}
                                />
                        },
                        {
                            label: "TACHES (" + (localLiensTaches != undefined ? localLiensTaches?.length : "0") + ")",
                            key: "7",
                            children:
                                <OngletTaches
                                    localAgence={localAgence} setLocalAgence={setLocalAgence}
                                    setActiveKey={setActiveKey}
                                />
                        },
                    ]}
                />
            }
        />
    );
});
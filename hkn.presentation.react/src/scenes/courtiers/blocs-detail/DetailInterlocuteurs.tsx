/* eslint-disable react-refresh/only-export-components */
import { DeleteOutlined, EditOutlined, MinusOutlined, PlusOutlined } from "@ant-design/icons";
import { List, Space, Tag } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import BoutonAction from "../../../composants/commun/BoutonAction";
import { BoutonShapeEnum, BoutonSizeEnum } from "../../../composants/commun/BoutonEnum";
import BoutonPopup from "../../../composants/commun/BoutonPopup";
import InfoCopiable from "../../../composants/commun/InfoCopiable";
import ItemListInvisibleActions from "../../../composants/commun/ItemListInvisibleActions";
import ReturnDiv from "../../../composants/commun/ReturnDiv";
import { Interlocuteur, FiltrerInterlocuteurCommand } from "../../../services/models/courtiers/interlocuteurs/Interlocuteur";
import { InterlocuteurCiviliteEnum } from "../../../services/models/courtiers/interlocuteurs/InterlocuteurCiviliteEnum";
import { FiltrerInterlocuteurEmailCommand } from "../../../services/models/courtiers/interlocuteurs/InterlocuteurEmail";
import { InterlocuteurRoleEnum, interlocuteurRoleItems } from "../../../services/models/courtiers/interlocuteurs/InterlocuteurRoleEnum";
import { InterlocuteurStatutEnum } from "../../../services/models/courtiers/interlocuteurs/InterlocuteurStatutEnum";
import { FiltrerInterlocuteurTelephoneCommand } from "../../../services/models/courtiers/interlocuteurs/InterlocuteurTelephone";
import { useStore } from "../../../services/stores/Store";
import ModifierAgenceInterlocuteur from "../blocs-modification/ModifierAgenceInterlocuteur";
interface IMyProps {
    agenceId: string,
    interlocuteurs: Interlocuteur[], setInterlocuteurs: (arg0: Interlocuteur[]) => void
}

export default observer(function ResumeAgenceInterlocuteurs(props: IMyProps) {
    const { interlocuteurStore, interlocuteurEmailStore, interlocuteurTelephoneStore } = useStore();
    const { filtrerInterlocuteurEmailFeature } = interlocuteurEmailStore;
    const { filtrerInterlocuteurTelephoneFeature } = interlocuteurTelephoneStore;
    const { filtrerInterlocuteursFeature, supprimerInterlocuteurFeature } = interlocuteurStore;

    const [localInterlocuteur, setLocalInterlocuteur] = useState<Interlocuteur>(props.interlocuteurs[0]);
    const [statut, setStatut] = useState<InterlocuteurStatutEnum | string>(InterlocuteurStatutEnum.Actif);
    const [role, setRole] = useState<InterlocuteurRoleEnum | string>(InterlocuteurRoleEnum.Collaborateur);
    const [civilite, setCivilite] = useState<InterlocuteurCiviliteEnum | string>(InterlocuteurCiviliteEnum.Mme);
    const [nom, setNom] = useState("");
    const [prenom, setPrenom] = useState("");
    const [adresseMail, setAdresseMail] = useState<string | undefined>(undefined);
    const [numeroTelephone, setNumeroTelephone] = useState<string | undefined>(undefined);

    const [ajoutInterlocuteur, setAjoutInterlocuteur] = useState(false);
    const [changeInterlocuteur, setChangeInterlocuteur] = useState(false);

    const handleAjoutClick = () => {
        const addedRole = props.interlocuteurs?.length == 0 ? InterlocuteurRoleEnum.RepresentantLegal : InterlocuteurRoleEnum.Collaborateur;
        setStatut(InterlocuteurStatutEnum.Actif);
        setRole(addedRole);
        setCivilite(InterlocuteurCiviliteEnum.Mme);
        setNom("");
        setPrenom("");
        setAdresseMail("");
        setNumeroTelephone("");
        setAjoutInterlocuteur(true);
    };

    const handleChangeClick = (interlocuteur: Interlocuteur) => {
        setLocalInterlocuteur(interlocuteur);
        setStatut(interlocuteur?.statut);
        setRole(interlocuteur?.role);
        setCivilite(interlocuteur?.civilite);
        setNom(interlocuteur?.nom);
        setPrenom(interlocuteur?.prenom);
        setAdresseMail(interlocuteur?.email?.adresseMail);
        setNumeroTelephone(interlocuteur?.telephone?.numeroTelephone);
        setChangeInterlocuteur(true);
    };

    const handleSupprimerInterlocuteur = (interlocuteur: Interlocuteur) => {
        supprimerInterlocuteurFeature(props.agenceId, interlocuteur.id)
            .then(() => {
                const interlocuteurFiltre = new FiltrerInterlocuteurCommand();
                interlocuteurFiltre.agenceId = props.agenceId;
                interlocuteurFiltre.statut = InterlocuteurStatutEnum.Actif;
                filtrerInterlocuteursFeature(interlocuteurFiltre)
                    .then(() => {
                        (interlocuteurStore.Interlocuteurs)?.map(interlocuteur => {
                            const interlocuteurEmailFiltre = new FiltrerInterlocuteurEmailCommand();
                            interlocuteurEmailFiltre.interlocuteurId = interlocuteur.id;
                            filtrerInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, interlocuteurEmailFiltre)
                                .then(() => {
                                    if (interlocuteurEmailStore.InterlocuteursEmail != undefined && interlocuteurEmailStore.InterlocuteursEmail.length > 0) {
                                        interlocuteur.email = interlocuteurEmailStore.InterlocuteursEmail[0];
                                    }
                                })

                            const interlocuteurTelephoneFiltre = new FiltrerInterlocuteurTelephoneCommand();
                            interlocuteurTelephoneFiltre.interlocuteurId = interlocuteur.id;
                            filtrerInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, interlocuteurTelephoneFiltre)
                                .then(() => {
                                    if (interlocuteurTelephoneStore.InterlocuteursTelephone != undefined && interlocuteurTelephoneStore.InterlocuteursTelephone.length > 0) {
                                        interlocuteur.telephone = interlocuteurTelephoneStore.InterlocuteursTelephone[0];
                                    }
                                })
                        })
                        const int = interlocuteurStore.Interlocuteurs?.sort((a) => a.role == InterlocuteurRoleEnum.RepresentantLegal ? -1 : 1);
                        props.setInterlocuteurs(int == undefined ? [] : int);
                    })
            })
    }

    return (
        <ReturnDiv
            content={
                <>
                    <Space direction="vertical" size="middle" style={{ display: 'flex' }}>
                        <div>
                            {ajoutInterlocuteur || changeInterlocuteur ?
                                <ModifierAgenceInterlocuteur
                                    interlocuteurs={props.interlocuteurs} setInterlocuteurs={props.setInterlocuteurs}
                                    agenceId={props.agenceId}
                                    ajout={ajoutInterlocuteur} setAjout={setAjoutInterlocuteur}
                                    change={changeInterlocuteur} setChange={setChangeInterlocuteur}
                                    interlocuteur={localInterlocuteur} setInterlocuteur={setLocalInterlocuteur}
                                    statut={statut} setStatut={setStatut}
                                    role={role} setRole={setRole}
                                    civilite={civilite} setCivilite={setCivilite}
                                    nom={nom} setNom={setNom}
                                    prenom={prenom} setPrenom={setPrenom}
                                    adresseMail={adresseMail} setAdresseMail={setAdresseMail}
                                    numeroTelephone={numeroTelephone} setNumeroTelephone={setNumeroTelephone}
                                    representantLegal={props.interlocuteurs?.length == 0}
                                />
                                : undefined
                            }
                        </div>
                        <div style={{ float: 'right' }}>
                            <BoutonAction shape={BoutonShapeEnum.round} size={BoutonSizeEnum.default} content={ajoutInterlocuteur || changeInterlocuteur ? <MinusOutlined /> : <PlusOutlined />} onClick={handleAjoutClick} />
                        </div>
                    </Space>
                    <List
                        itemLayout="horizontal"
                        dataSource={props.interlocuteurs}
                        style={{ width: '100%' }}
                        renderItem={(interlocuteur, index) => (
                            <ItemListInvisibleActions
                                key={index}
                                avatar={<Tag>{interlocuteurRoleItems.find(e => e.label == interlocuteur.role)?.tag}</Tag>}
                                titre={<InfoCopiable info={interlocuteur.civilite + " " + interlocuteur.nomPrenom} />}
                                description={
                                    <>
                                        <div>
                                            {interlocuteur.email != undefined ?
                                                <InfoCopiable info={interlocuteur.email?.adresseMail} />
                                                : undefined
                                            }
                                        </div>
                                        <div>
                                            {interlocuteur.telephone != undefined ?
                                                <InfoCopiable info={interlocuteur.telephone?.numeroTelephone} />
                                                : undefined
                                            }
                                        </div>
                                    </>
                                }
                                action={
                                    <Space direction="horizontal" style={{ justifyContent: 'right', alignItems: "baseline" }}>
                                        <div>{interlocuteur.statut != InterlocuteurStatutEnum.Actif ? interlocuteur.statut : undefined}</div>
                                        <>
                                            <BoutonAction shape={BoutonShapeEnum.circle} size={BoutonSizeEnum.default} content={<EditOutlined />} onClick={() => handleChangeClick(interlocuteur)} />
                                            <BoutonPopup
                                                texte="Supprimer l'interlocuteur ?"
                                                shape={BoutonShapeEnum.circle}
                                                size={BoutonSizeEnum.default}
                                                content={<DeleteOutlined />}
                                                disabled={interlocuteur.role == InterlocuteurRoleEnum.RepresentantLegal && props.interlocuteurs?.length <= 1}
                                                onClick={() => handleSupprimerInterlocuteur(interlocuteur)}
                                            />
                                        </>
                                    </Space>
                                }
                            />
                        )}
                    />
                </>
            }
        />        
    );
});
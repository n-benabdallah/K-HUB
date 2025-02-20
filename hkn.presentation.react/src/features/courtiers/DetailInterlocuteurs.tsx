/* eslint-disable react-refresh/only-export-components */
import { DeleteOutlined, EditOutlined, MinusOutlined, PlusOutlined } from "@ant-design/icons";
import { List, Space, Tag } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { FiltrerInterlocuteurCommand, Interlocuteur } from "../../app/models/courtiers/interlocuteurs/Interlocuteur";
import { InterlocuteurCiviliteEnum } from "../../app/models/courtiers/interlocuteurs/InterlocuteurCiviliteEnum";
import { InterlocuteurRoleEnum } from "../../app/models/courtiers/interlocuteurs/InterlocuteurRoleEnum";
import { InterlocuteurStatutEnum } from "../../app/models/courtiers/interlocuteurs/InterlocuteurStatutEnum";
import { useStore } from "../../app/stores/Store";
import BoutonAction from "../composants/BoutonAction";
import InfoCopiable from "../composants/InfoCopiable";
import ItemListInvisibleActions from "../composants/ItemListInvisibleActions";
import BoutonPopup from "../composants/BoutonPopup";
import ReturnDiv from "../composants/ReturnDiv";
import ModifierAgenceInterlocuteur from "./ModifierAgenceInterlocuteur";
import { BoutonShape, BoutonSize } from "../composants/BoutonEnum";
import { FiltrerInterlocuteurEmailCommand } from "../../app/models/courtiers/interlocuteurs/InterlocuteurEmail";
import { FiltrerInterlocuteurTelephoneCommand } from "../../app/models/courtiers/interlocuteurs/InterlocuteurTelephone";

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

    const [toDelete, setToDelete] = useState(false);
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
                            <BoutonAction shape={BoutonShape.round} size={BoutonSize.default} content={ajoutInterlocuteur || changeInterlocuteur ? <MinusOutlined /> : <PlusOutlined />} onClick={handleAjoutClick} />
                        </div>
                    </Space>
                    <List
                        itemLayout="horizontal"
                        dataSource={props.interlocuteurs}
                        style={{ width: '100%' }}
                        renderItem={(interlocuteur, index) => (
                            <ItemListInvisibleActions key={index}
                                avatar={interlocuteur.role == InterlocuteurRoleEnum.RepresentantLegal ? <Tag>Repr</Tag> : <Tag>Coll</Tag>}
                                titre={<InfoCopiable info={interlocuteur.civilite + " " + interlocuteur.nomPrenom} />}
                                description={<><div>{<InfoCopiable info={interlocuteur.email?.adresseMail} />}</div><div>{<InfoCopiable info={interlocuteur.telephone?.numeroTelephone} />}</div></>}
                                action={
                                    <Space direction="horizontal" style={{ justifyContent: 'right', alignItems: "baseline" }}>
                                        <div>{interlocuteur.statut != InterlocuteurStatutEnum.Actif ? interlocuteur.statut : undefined}</div>
                                        <>
                                            <BoutonAction shape={BoutonShape.circle} size={BoutonSize.default} content={<EditOutlined />} onClick={() => handleChangeClick(interlocuteur)} />
                                            <BoutonPopup
                                                texte="Supprimer l'interlocuteur ?"
                                                shape={BoutonShape.circle}
                                                size={BoutonSize.default}
                                                content={<DeleteOutlined />}
                                                disabled={interlocuteur.role == InterlocuteurRoleEnum.RepresentantLegal && props.interlocuteurs?.length <= 1}
                                                onClick={() => {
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
                                                                    setToDelete(false);
                                                                })
                                                        })
                                                }}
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
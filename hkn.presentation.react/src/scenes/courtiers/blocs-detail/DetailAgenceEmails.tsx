/* eslint-disable react-refresh/only-export-components */
import { DeleteOutlined, EditOutlined, MinusOutlined, PlusOutlined } from "@ant-design/icons";
import { Flex, List, Space, Tag } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import BoutonAction from "../../../composants/commun/BoutonAction";
import { BoutonShapeEnum, BoutonSizeEnum } from "../../../composants/commun/BoutonEnum";
import BoutonPopup from "../../../composants/commun/BoutonPopup";
import InfoCopiable from "../../../composants/commun/InfoCopiable";
import ItemListInvisibleActions from "../../../composants/commun/ItemListInvisibleActions";
import ReturnDiv from "../../../composants/commun/ReturnDiv";
import { AgenceEmail, FiltrerAgenceEmailCommand } from "../../../services/models/courtiers/agences/AgenceEmail";
import { EmailFonctionEnum, emailFonctionItems } from "../../../services/models/courtiers/common/EmailFonctionEnum";
import { useStore } from "../../../services/stores/Store";
import ModifierAgenceEmail from "../blocs-modification/ModifierAgenceEmail";

interface IMyProps {
    agenceId: string,
    emails: AgenceEmail[], setEmails: (arg0: AgenceEmail[]) => void
}

export default observer(function DetailAgenceEmails(props: IMyProps) {
    const { agenceEmailStore } = useStore();
    const { filtrerAgenceEmailFeature, supprimerAgenceEmailFeature } = agenceEmailStore;

    const [localEmail, setLocalEmail] = useState(props.emails[0]);
    const [adresseEmail, setAdresseEmail] = useState<string|undefined>("");
    const [libelle, setLibelle] = useState("");
    const [fonction, setFonction] = useState<EmailFonctionEnum | string>(EmailFonctionEnum.Supplementaire);

    const [ajoutEmail, setAjoutEmail] = useState(false);
    const [changeEmail, setChangeEmail] = useState(false);


    const handleAjoutClick = () => {
        setChangeEmail(false);
        if (ajoutEmail || changeEmail) {
            setAjoutEmail(false);
            setChangeEmail(false);
        }
        else {
            const addedFonction = props.emails?.length == 0 ? EmailFonctionEnum.Defaut : EmailFonctionEnum.Supplementaire;
            setFonction(addedFonction);
            setAdresseEmail("");
            setLibelle("");
            setAjoutEmail(true);
        }
    };

    const handleChangeClick = (email: AgenceEmail) => {
        setLocalEmail(email);
        setAdresseEmail(email?.adresseMail);
        setLibelle(email?.libelle);
        setFonction(email?.fonction);
        setChangeEmail(true);
    };

    const handleCancel = () => {
        setAjoutEmail(false);
        setChangeEmail(false);
    };

    const handleSupprimerEmail = (email: AgenceEmail) => {
        supprimerAgenceEmailFeature(props.agenceId, email.id)
            .then(() => {
                const emailFiltre = new FiltrerAgenceEmailCommand();
                emailFiltre.agenceId = props.agenceId;
                emailFiltre.inclureSupprime = false;
                filtrerAgenceEmailFeature(props.agenceId, emailFiltre)
                    .then(() => {
                        const mails = agenceEmailStore.AgencesEmails;
                        props.setEmails(mails == undefined ? [] : mails);
                        handleCancel();
                    })
            })
    }

    return (
        <ReturnDiv
            content={
                <div style={{ whiteSpace: 'nowrap' }}>
                    <Flex justify="space-between">
                        <div>
                            {ajoutEmail || changeEmail ?
                                <ModifierAgenceEmail
                                    agenceId={props.agenceId}
                                    email={localEmail}
                                    setEmails={props.setEmails}
                                    fonction={fonction} setFonction={setFonction}
                                    adresseMail={adresseEmail} setAdresseMail={setAdresseEmail}
                                    libelle={libelle} setLibelle={setLibelle}
                                    ajout={ajoutEmail} setAjout={setAjoutEmail}
                                    change={changeEmail} setChange={setChangeEmail}
                                    emailDefaut={props.emails?.length == 0}
                                />
                                : undefined
                            }
                        </div>
                        <div style={{ float: "right" }}>
                            <BoutonAction shape={BoutonShapeEnum.round} size={BoutonSizeEnum.default} content={ajoutEmail || changeEmail ? <MinusOutlined /> : <PlusOutlined />} onClick={handleAjoutClick} />
                        </div>
                    </Flex>
                    <List
                        size="small"
                        itemLayout="horizontal"
                        dataSource={props.emails}
                        renderItem={(email, index) => (
                            <ItemListInvisibleActions
                                key={index}
                                avatar={<Tag>{emailFonctionItems.find(e => e.label == email.fonction)?.tag}</Tag>}
                                titre={<InfoCopiable info={email.adresseMail} />}
                                description={<div style={{ fontStyle: "italic" }}>{email.libelle}</div>}
                                action={
                                    <Space direction="horizontal" style={{ width: '100%', justifyContent: 'right', alignItems: "baseline" }}>
                                        <>
                                            <BoutonAction shape={BoutonShapeEnum.circle} size={BoutonSizeEnum.default} content={<EditOutlined />} onClick={() => handleChangeClick(email)} />
                                            <BoutonPopup
                                                texte="Supprimer l'email ?"
                                                shape={BoutonShapeEnum.circle}
                                                size={BoutonSizeEnum.default}
                                                content={<DeleteOutlined />}
                                                disabled={email.fonction == EmailFonctionEnum.Defaut}
                                                onClick={() => handleSupprimerEmail(email)}
                                            />
                                        </>
                                    </Space>
                                }
                            />
                        )}
                    />
                </div>
            }
        />
    );
});
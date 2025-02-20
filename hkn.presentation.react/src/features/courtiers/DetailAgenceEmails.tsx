/* eslint-disable react-refresh/only-export-components */
import { DeleteOutlined, EditOutlined, MinusOutlined, PlusOutlined } from "@ant-design/icons";
import { Flex, List, Space, Tag, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { AgenceEmail, FiltrerAgenceEmailCommand } from "../../app/models/courtiers/agences/AgenceEmail";
import { EmailFonctionEnum } from "../../app/models/courtiers/common/EmailFonctionEnum";
import { useStore } from "../../app/stores/Store";
import BoutonAction from "../composants/BoutonAction";
import InfoCopiable from "../composants/InfoCopiable";
import ItemListInvisibleActions from "../composants/ItemListInvisibleActions";
import BoutonPopup from "../composants/BoutonPopup";
import ModifierAgenceEmail from "./ModifierAgenceEmail";
import ReturnDiv from "../composants/ReturnDiv";
import { BoutonShape, BoutonSize } from "../composants/BoutonEnum";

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

    const [toDelete, setToDelete] = useState(false);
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
        setToDelete(false);
        setAjoutEmail(false);
        setChangeEmail(false);
    };

    return (
        <ReturnDiv
            content={
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap' }}>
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
                            <BoutonAction shape={BoutonShape.round} size={BoutonSize.default} content={ajoutEmail || changeEmail ? <MinusOutlined /> : <PlusOutlined />} onClick={handleAjoutClick} />
                        </div>
                    </Flex>
                    <List
                        size="small"
                        itemLayout="horizontal"
                        dataSource={props.emails}
                        renderItem={(email, index) => (
                            <ItemListInvisibleActions
                                key={index}
                                avatar={
                                    <Tag>
                                        {email.fonction == "Defaut" ? "Def"
                                            : email.fonction == "Affichage" ? "Aff"
                                                : email.fonction == "BordereauCommissions" ? "Com"
                                                    : email.fonction == "Production" ? "Prd"
                                                        : email.fonction == "Impaye" ? "Imp"
                                                            : email.fonction == "Supplementaire" ? "Sup"
                                                                : undefined}
                                    </Tag>
                                }
                                titre={<InfoCopiable info={email.adresseMail} />}
                                description={<div style={{ fontStyle: "italic" }}>{email.libelle}</div>}
                                action={
                                    <Space direction="horizontal" style={{ width: '100%', justifyContent: 'right', alignItems: "baseline" }}>
                                        <>
                                            <BoutonAction shape={BoutonShape.circle} size={BoutonSize.default} content={<EditOutlined />} onClick={() => handleChangeClick(email)} />
                                            <BoutonPopup
                                                texte="Supprimer l'email ?"
                                                shape={BoutonShape.circle}
                                                size={BoutonSize.default}
                                                content={<DeleteOutlined />}
                                                disabled={email.fonction == "Defaut"}
                                                onClick={() =>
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
                                            />
                                        </>
                                    </Space>
                                }
                            />
                        )}
                    />
                </Typography.Title>
            }
        />
    );
});
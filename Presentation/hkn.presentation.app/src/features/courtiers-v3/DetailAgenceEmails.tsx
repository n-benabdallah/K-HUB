/* eslint-disable react-refresh/only-export-components */
import { EditOutlined, MinusOutlined, PlusOutlined } from "@ant-design/icons";
import { Flex, List, Space, Tag, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { AgenceEmail } from "../../app/models/courtiers/agences/AgenceEmail";
import { useStore } from "../../app/stores/Store";
import ActionButton from "../composants/ActionButton";
import ItemListInvisibleActions from "../composants/ItemListInvisibleActions";
import TimerButton from "../composants/TimerButton";
import AjouterAgenceEmail from "./AjouterAgenceEmail";
import InfoCopiable from "../composants/InfoCopiable";

interface IMyProps { agenceId: string, emails: AgenceEmail[], setEmails}

export default observer(function DetailAgenceEmails(props: IMyProps) {
    const { agenceEmailStore } = useStore();
    const { filtrerAgenceEmailFeature, supprimerAgenceEmailFeature } = agenceEmailStore;
    const [toDelete, setToDelete] = useState(false);
    const [ajoutEmail, setAjoutEmail] = useState(false);
    const [changeEmail, setChangeEmail] = useState(false);
    const [localEmail, setLocalEmail] = useState(undefined);

    const [adresseEmail, setAdresseEmail] = useState("");
    const [libelle, setLibelle] = useState("");
    const [fonction, setFonction] = useState("Supplementaire");

    function majRender(emails: AgenceEmail[]) {
        props.setEmails(emails);
    }

    const handleCancel = () => {
        setToDelete(false);
        setAjoutEmail(false);
        setChangeEmail(false);
    };

    const handleChangeClick = (email) => {
        setLocalEmail(email);
        setAdresseEmail(email?.adresseMail);
        setLibelle(email?.libelle);
        setFonction(email?.fonction);
        setChangeEmail(true);
    };

    const handleAjoutClick = () => {
        setChangeEmail(false);
        if (ajoutEmail || changeEmail) {
            setAjoutEmail(false);
            setChangeEmail(false);
        } else {
            const addedFonction = props.emails?.length == 0 ? "Defaut" : "Supplementaire";
            setFonction(addedFonction);
            setAdresseEmail("");
            setLibelle("");
            setAjoutEmail(true);
        }
    };

    return (
        <Flex id="flexEmail" style={{ height: '100%' }}>
            <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap' }}>
                <Flex justify="space-between" align="baseline">
                    <div>
                        {ajoutEmail || changeEmail ?
                            <AjouterAgenceEmail majRender={majRender} agenceId={props.agenceId} ajout={ajoutEmail} setAjout={setAjoutEmail} change={changeEmail} setChange={setChangeEmail} email={localEmail}
                                fonction={fonction} setFonction={setFonction} adresseMail={adresseEmail} setAdresseMail={setAdresseEmail} libelle={libelle} setLibelle={setLibelle} emailDefaut={props.emails?.length == 0} />
                            : undefined
                        }
                    </div>
                    <div style={{ float: "right"/*position: "relative", justifyItems: "right" */}}>
                        <ActionButton content={ajoutEmail || changeEmail ? <MinusOutlined /> : <PlusOutlined />} onClick={handleAjoutClick} shape={"round"} size={undefined} />
                    </div>
                </Flex>
                <List
                    size="small"
                    itemLayout="horizontal"
                    dataSource={props.emails}
                    style={{ width: document.getElementById("flexEmail")?.clientWidth }}
                    renderItem={(email, index) => (
                        <ItemListInvisibleActions key={index} 
                            avatar={email.fonction != "Defaut" ?
                                <Tag>
                                {email.fonction == "Affichage" ? "Aff"
                                : email.fonction == "BordereauCommissions" ? "Com"
                                : email.fonction == "Production" ? "Prd"
                                : email.fonction == "Impaye" ? "Imp"
                                : email.fonction == "Supplementaire" ? "Sup"
                                : undefined}
                                </Tag>
                                : undefined}
                            titre={<InfoCopiable info={email.adresseMail} />/* email.adresseMail*/}
                            description={<div style={{ fontStyle: "italic" }}>{email.libelle}</div> }
                            action={    
                                <Space direction="horizontal" style={{ width: '100%', justifyContent: 'right', alignItems: "baseline" }}>
                                    <>
                                        <ActionButton content={<EditOutlined />} onClick={() => handleChangeClick(email)} shape={"circle"} size={undefined} />
                                        <TimerButton timer={10} whileWaiting={setToDelete} disabled={email.fonction == "Defaut"}
                                            onClick={() =>
                                                supprimerAgenceEmailFeature(props.agenceId, email.id)
                                                .then(() => {
                                                    filtrerAgenceEmailFeature(props.agenceId, "agenceId=" + props.agenceId + "&InclureNonActif=false")
                                                    .then(() => {
                                                        majRender(agenceEmailStore.AgencesEmails!);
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
        </Flex>
    );
});
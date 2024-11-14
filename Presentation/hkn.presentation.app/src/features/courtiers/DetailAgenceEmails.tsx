/* eslint-disable react-refresh/only-export-components */
import { EditOutlined, MinusOutlined, PlusOutlined } from "@ant-design/icons";
import { Button, Divider, Flex, Form, List, Skeleton, Space, Tag, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { AgenceEmail } from "../../app/models/courtiers/agences/AgenceEmail";
import { useStore } from "../../app/stores/Store";
import TimerButton from "../composants/TimerButton";
import AjouterAgenceEmail from "./AjouterAgenceEmail";
import InfiniteScroll from "react-infinite-scroll-component";

interface IMyProps { agenceId: string, emails: AgenceEmail[], setEmails}

export default observer(function DetailAgenceEmails(props: IMyProps) {
    const { agenceEmailStore } = useStore();
    const { filtrerAgenceEmailFeature, supprimerAgenceEmailFeature } = agenceEmailStore;
    const [hover, setHover] = useState(false);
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
        <div onMouseEnter={() => setHover(true)}
            onMouseLeave={() => setHover(false)}
        //style={{ border: "1px solid lightgray", backgroundColor: "transparent" }}
        >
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
                        <Button
                            style={{
                                color: ajoutEmail || changeEmail ? "gray" : "green", borderColor: ajoutEmail || changeEmail ? "gray" : "green",
                                position: "relative", justifyItems: "right"
                            }}
                            id="button"
                            shape="round"
                            onClick={handleAjoutClick}
                        >
                            {ajoutEmail || changeEmail ?
                                <MinusOutlined />
                                : <PlusOutlined />
                            }
                        </Button>
                    </Flex>
                    <List
                        itemLayout="horizontal"
                        dataSource={props.emails}
                        style={{ width: document.getElementById("flexEmail")?.clientWidth }}
                        renderItem={(email, index) => (
                            <List.Item key={email}>
                                <List.Item.Meta
                                    avatar={email.fonction != "Defaut" ? <Tag>{email.fonction}</Tag> : undefined}
                                    title={email.adresseMail}
                                    style={{ display: "flex", justifyContent: "space-between" }}
                                />
                                <Space direction="horizontal" style={{ width: '100%', justifyContent: 'right', alignItems: "baseline" }}>
                                    <div>{email.libelle}</div>
                                        <Form.Item>
                                            <Button shape="circle" style={{ borderColor: "darkorange", marginLeft:"10px" }} onClick={() => handleChangeClick(email)}>
                                                <EditOutlined style={{ color: "darkorange" }} />
                                            </Button>
                                        </Form.Item>
                                        <Form.Item>
                                        <TimerButton timer={10} whileWaiting={setToDelete} disabled={email.fonction == "Defaut"}
                                            onClick={() =>
                                                supprimerAgenceEmailFeature(props.agenceId, email.id)
                                                .then(() => {
                                                    filtrerAgenceEmailFeature(props.agenceId, "agenceId=" + props.agenceId + "&InclureNonActif=false")
                                                    .then(() => {
                                                        majRender(agenceEmailStore.AgencesEmails!);
                                                        handleCancel();
                                                    })
                                                })}
                                            />
                                        </Form.Item>
                                </Space>
                            </List.Item>
                        )}
                    />
                </Typography.Title>
            </Flex>
        </div>
    );
});
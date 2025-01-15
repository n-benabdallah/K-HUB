/* eslint-disable react-refresh/only-export-components */
import { EditOutlined, MinusOutlined, PlusOutlined } from "@ant-design/icons";
import { Button, Flex, Form, List, Space, Tag, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { AgenceTelephone } from "../../app/models/courtiers/agences/AgenceTelephone";
import { useStore } from "../../app/stores/Store";
import TimerButton from "../composants/TimerButton";
import AjouterAgenceTelephone from "./AjouterAgenceTelephone";

interface IMyProps { agenceId: string, telephones: AgenceTelephone[], setTelephones }

export default observer(function DetailAgenceTelephones(props: IMyProps) {
    const { agenceTelephoneStore } = useStore();
    const { filtrerAgenceTelephoneFeature, supprimerAgenceTelephoneFeature } = agenceTelephoneStore;
    const [boutonAction, setBoutonAction] = useState(false);
    const [toDelete, setToDelete] = useState(false);
    const [ajoutTelephone, setAjoutTelephone] = useState(false);
    const [changeTelephone, setChangeTelephone] = useState(false);
    const [localTelephone, setLocalTelephone] = useState(undefined);

    const [adresseTelephone, setAdresseTelephone] = useState("");
    const [libelle, setLibelle] = useState("");
    const [fonction, setFonction] = useState("Supplementaire");

    function majRender(telephones: AgenceTelephone[]) {
        props.setTelephones(telephones);
    }

    const handleCancel = () => {
        setToDelete(false);
        setAjoutTelephone(false);
        setChangeTelephone(false);
    };

    const handleChangeClick = (telephone) => {
        setLocalTelephone(telephone);
        setAdresseTelephone(telephone?.numeroTelephone);
        setLibelle(telephone?.libelle);
        setFonction(telephone?.fonction);
        setChangeTelephone(true);
    };

    const handleAjoutClick = () => {
        setChangeTelephone(false);
        if (ajoutTelephone || changeTelephone) {
            setAjoutTelephone(false);
            setChangeTelephone(false);
        } else {
            const addedFonction = props.telephones?.length == 0 ? "Defaut" : "Supplementaire";
            setFonction(addedFonction);
            setAdresseTelephone("");
            setLibelle("");
            setAjoutTelephone(true);
        }
    };

    return (
        <Flex id="flexTelephone" style={{ height: '100%' }}>
            <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap' }}>
                <Flex justify="space-between" align="baseline">
                    <div>
                        {ajoutTelephone || changeTelephone ?
                            <AjouterAgenceTelephone majRender={majRender} agenceId={props.agenceId} ajout={ajoutTelephone} setAjout={setAjoutTelephone} change={changeTelephone} setChange={setChangeTelephone} telephone={localTelephone}
                                fonction={fonction} setFonction={setFonction} numeroTelephone={adresseTelephone} setNumeroTelephone={setAdresseTelephone} libelle={libelle} setLibelle={setLibelle} telephoneDefaut={props.telephones?.length == 0} />
                            : undefined
                        }
                    </div>
                    <Button
                        style={{
                            color: ajoutTelephone || changeTelephone ? "gray" : "green", borderColor: ajoutTelephone || changeTelephone ? "gray" : "green",
                            position: "relative", justifyItems: "right"
                        }}
                        id="button"
                        shape="round"
                        onClick={handleAjoutClick}
                    >
                        {ajoutTelephone || changeTelephone ?
                            <MinusOutlined />
                            : <PlusOutlined />
                        }
                    </Button>
                </Flex>

                <div onMouseOver={() => setBoutonAction(true)} onMouseOut={() => setBoutonAction(false)}>
                    <List
                        size="small"
                        itemLayout="horizontal"
                        dataSource={props.telephones}
                        style={{ width: document.getElementById("flexTelephone")?.clientWidth }}
                        renderItem={(telephone, index) => (
                            <List.Item key={telephone}>
                                <List.Item.Meta
                                    avatar={telephone.fonction != "Defaut" ?
                                        <Tag>
                                            {telephone.fonction == "Affichage" ? "Aff"
                                                : telephone.fonction == "Supplementaire" ? "Sup"
                                                    : undefined}
                                        </Tag>
                                        : undefined}
                                    title={telephone.numeroTelephone}
                                    description={<div style={{ fontStyle: "italic" }}>{telephone.libelle}</div>}
                                    style={{ display: "flex", justifyContent: "space-between" }}
                                />
                                <Space direction="horizontal" style={{ width: '100%', justifyContent: 'right', alignItems: "baseline" }}>
                                    {boutonAction ?
                                        <>
                                            <Form.Item>
                                                <Button shape="circle" style={{ borderColor: "darkorange", marginLeft: "10px" }} onClick={() => handleChangeClick(telephone)}>
                                                    <EditOutlined style={{ color: "darkorange" }} />
                                                </Button>
                                            </Form.Item>
                                            <Form.Item>
                                                <TimerButton timer={10} whileWaiting={setToDelete} disabled={telephone.fonction == "Defaut"}
                                                    onClick={() =>
                                                        supprimerAgenceTelephoneFeature(props.agenceId, telephone.id)
                                                            .then(() => {
                                                                filtrerAgenceTelephoneFeature(props.agenceId, "agenceId=" + props.agenceId + "&InclureNonActif=false")
                                                                    .then(() => {
                                                                        majRender(agenceTelephoneStore.AgencesTelephones!);
                                                                        handleCancel();
                                                                    })
                                                            })}
                                                />
                                            </Form.Item>
                                        </>
                                        : undefined
                                    }
                                </Space>
                            </List.Item>
                        )}
                    />
                </div>
            </Typography.Title>
        </Flex>
    );
});
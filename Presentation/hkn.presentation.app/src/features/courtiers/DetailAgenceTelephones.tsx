/* eslint-disable react-refresh/only-export-components */
import { DeleteOutlined, EditOutlined, MinusOutlined, PlusOutlined } from "@ant-design/icons";
import { Flex, List, Space, Tag, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { AgenceTelephone } from "../../app/models/courtiers/agences/AgenceTelephone";
import { TelephoneFonctionEnum } from "../../app/models/courtiers/common/TelephoneFonctionEnum";
import { useStore } from "../../app/stores/Store";
import ActionButton from "../composants/ActionButton";
import InfoCopiable from "../composants/InfoCopiable";
import ItemListInvisibleActions from "../composants/ItemListInvisibleActions";
import PopupButton from "../composants/PopupButton";
import ModifierAgenceTelephone from "./ModifierAgenceTelephone";
import ReturnDiv from "../composants/ReturnDiv";

interface IMyProps {
    agenceId: string,
    telephones: AgenceTelephone[], setTelephones: (arg0: AgenceTelephone[]) => void
}

export default observer(function DetailAgenceTelephones(props: IMyProps) {
    const { agenceTelephoneStore } = useStore();
    const { filtrerAgenceTelephoneFeature, supprimerAgenceTelephoneFeature } = agenceTelephoneStore;

    const [localTelephone, setLocalTelephone] = useState(props.telephones[0]);
    const [numeroTelephone, setNumeroTelephone] = useState <string|undefined>("");
    const [libelle, setLibelle] = useState("");
    const [fonction, setFonction] = useState<TelephoneFonctionEnum | string>("Supplementaire");

    const [toDelete, setToDelete] = useState(false);
    const [ajoutTelephone, setAjoutTelephone] = useState(false);
    const [changeTelephone, setChangeTelephone] = useState(false);

    const handleAjoutClick = () => {
        setChangeTelephone(false);
        if (ajoutTelephone || changeTelephone) {
            setAjoutTelephone(false);
            setChangeTelephone(false);
        }
        else {
            const addedFonction = props.telephones?.length == 0 ? "Defaut" : "Supplementaire";
            setFonction(addedFonction);
            setNumeroTelephone("");
            setLibelle("");
            setAjoutTelephone(true);
        }
    };

    const handleChangeClick = (telephone: AgenceTelephone) => {
        setLocalTelephone(telephone);
        setNumeroTelephone(telephone?.numeroTelephone);
        setLibelle(telephone?.libelle);
        setFonction(telephone?.fonction);
        setChangeTelephone(true);
    };

    const handleCancel = () => {
        setToDelete(false);
        setAjoutTelephone(false);
        setChangeTelephone(false);
    };

    return (
        <ReturnDiv
            content={
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap' }}>
                    <Flex justify="space-between">
                        <div>
                            {ajoutTelephone || changeTelephone ?
                                <ModifierAgenceTelephone
                                    agenceId={props.agenceId}
                                    telephone={localTelephone}
                                    setTelephones={props.setTelephones}
                                    fonction={fonction} setFonction={setFonction}
                                    numeroTelephone={numeroTelephone} setNumeroTelephone={setNumeroTelephone}
                                    libelle={libelle} setLibelle={setLibelle}
                                    ajout={ajoutTelephone} setAjout={setAjoutTelephone}
                                    change={changeTelephone} setChange={setChangeTelephone}
                                    telephoneDefaut={props.telephones?.length == 0} />
                                : undefined
                            }
                        </div>
                        <div style={{ float: "right" }}>
                            <ActionButton shape="round" size="medium" content={ajoutTelephone || changeTelephone ? <MinusOutlined /> : <PlusOutlined />} onClick={handleAjoutClick} />
                        </div>
                    </Flex>
                    <List
                        size="small"
                        itemLayout="horizontal"
                        dataSource={props.telephones}
                        renderItem={(telephone, index) => (
                            <ItemListInvisibleActions
                                key={index}
                                avatar={
                                    <Tag>
                                        {telephone.fonction == "Defaut" ? "Def"
                                            : telephone.fonction == "Affichage" ? "Aff"
                                                : telephone.fonction == "Supplementaire" ? "Sup"
                                                    : undefined}
                                    </Tag>
                                }
                                titre={<InfoCopiable info={telephone.numeroTelephone} />}
                                description={<div style={{ fontStyle: "italic" }}>{telephone.libelle}</div>}
                                action={
                                    <Space direction="horizontal" style={{ width: '100%', justifyContent: 'right', alignItems: "baseline" }}>
                                        <>
                                            <ActionButton content={<EditOutlined />} onClick={() => handleChangeClick(telephone)} shape={"circle"} size={undefined} />
                                            <PopupButton
                                                texte="Supprimer le telephone ?"
                                                shape="circle"
                                                size="medium"
                                                content={<DeleteOutlined />}
                                                disabled={telephone.fonction == "Defaut"}
                                                onClick={() =>
                                                    supprimerAgenceTelephoneFeature(props.agenceId, telephone.id)
                                                        .then(() => {
                                                            filtrerAgenceTelephoneFeature(props.agenceId, "agenceId=" + props.agenceId + "&InclureNonActif=false")
                                                                .then(() => {
                                                                    const tels = agenceTelephoneStore.AgencesTelephones;
                                                                    props.setTelephones(tels == undefined ? [] : tels);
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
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
import { AgenceTelephone, FiltrerAgenceTelephoneCommand } from "../../../services/models/courtiers/agences/AgenceTelephone";
import { TelephoneFonctionEnum, telephoneFonctionItems } from "../../../services/models/courtiers/common/TelephoneFonctionEnum";
import { useStore } from "../../../services/stores/Store";
import ModifierAgenceTelephone from "../blocs-modification/ModifierAgenceTelephone";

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
    const [fonction, setFonction] = useState<TelephoneFonctionEnum | string>(TelephoneFonctionEnum.Supplementaire);

    const [ajoutTelephone, setAjoutTelephone] = useState(false);
    const [changeTelephone, setChangeTelephone] = useState(false);

    const handleAjoutClick = () => {
        setChangeTelephone(false);
        if (ajoutTelephone || changeTelephone) {
            setAjoutTelephone(false);
            setChangeTelephone(false);
        }
        else {
            const addedFonction = props.telephones?.length == 0 ? TelephoneFonctionEnum.Defaut : TelephoneFonctionEnum.Supplementaire;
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
        setAjoutTelephone(false);
        setChangeTelephone(false);
    };

    const handleSupprimerTelephone = (telephone: AgenceTelephone) => {
        supprimerAgenceTelephoneFeature(props.agenceId, telephone.id)
            .then(() => {
                const telephoneFiltre = new FiltrerAgenceTelephoneCommand();
                telephoneFiltre.agenceId = props.agenceId;
                telephoneFiltre.inclureSupprime = false;
                filtrerAgenceTelephoneFeature(props.agenceId, telephoneFiltre)
                    .then(() => {
                        const tels = agenceTelephoneStore.AgencesTelephones;
                        props.setTelephones(tels == undefined ? [] : tels);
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
                            <BoutonAction shape={BoutonShapeEnum.round} size={BoutonSizeEnum.default} content={ajoutTelephone || changeTelephone ? <MinusOutlined /> : <PlusOutlined />} onClick={handleAjoutClick} />
                        </div>
                    </Flex>
                    <List
                        size="small"
                        itemLayout="horizontal"
                        dataSource={props.telephones}
                        renderItem={(telephone, index) => (
                            <ItemListInvisibleActions
                                key={index}
                                avatar={<Tag>{telephoneFonctionItems.find(e => e.label == telephone.fonction)?.tag}</Tag>}
                                titre={<InfoCopiable info={telephone.numeroTelephone} />}
                                description={<div style={{ fontStyle: "italic" }}>{telephone.libelle}</div>}
                                action={
                                    <Space direction="horizontal" style={{ width: '100%', justifyContent: 'right', alignItems: "baseline" }}>
                                        <>
                                            <BoutonAction shape={BoutonShapeEnum.circle} size={BoutonSizeEnum.default} content={<EditOutlined />} onClick={() => handleChangeClick(telephone)} />
                                            <BoutonPopup
                                                texte="Supprimer le telephone ?"
                                                shape={BoutonShapeEnum.circle}
                                                size={BoutonSizeEnum.default}
                                                content={<DeleteOutlined />}
                                                disabled={telephone.fonction == TelephoneFonctionEnum.Defaut}
                                                onClick={() => handleSupprimerTelephone(telephone)}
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
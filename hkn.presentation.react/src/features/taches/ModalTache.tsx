/* eslint-disable react-refresh/only-export-components */
import { CaretDownOutlined, CaretUpOutlined, EditOutlined, WarningOutlined } from "@ant-design/icons";
import { Button, Divider, Form, Modal, Popover, Space, Steps, StepsProps } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { FiltrerLienTacheCommand, LienTache } from "../../app/models/taches/LienTache";
import { categorieItems, TacheCategorieEnum } from '../../app/models/taches/TacheCategorieEnum';
import { criticiteItems, TacheCriticiteEnum } from '../../app/models/taches/TacheCriticiteEnum';
import { TacheStatutEnum } from "../../app/models/taches/TacheStatutEnum";
import { TacheTypeEnum } from "../../app/models/taches/TacheTypeEnum";
import { users } from '../../app/models/Users';
import { useStore } from "../../app/stores/Store";
import BoutonTimer from "../composants/BoutonTimer";
import ReturnDiv from "../composants/ReturnDiv";
import { BoutonShapeEnum } from "../composants/BoutonEnum";
import { LienTacheCoucheMetierEnum } from "../../app/models/taches/LienTacheCoucheMetierEnum";

interface IMyProps {
    lienTache: LienTache, 
    setLiensTaches: (arg0: LienTache[] | undefined) => void,
    coucheMetierId: string, 
    coucheMetier: string | LienTacheCoucheMetierEnum,
    statut: string | TacheStatutEnum | undefined, setStatut: (arg0: string | TacheStatutEnum | undefined) => void,
    categorie: string | TacheCategorieEnum | undefined, setCategorie: (arg0: string | TacheCategorieEnum | undefined) => void,
    type: string | TacheTypeEnum | undefined, setType: (arg0: string | TacheTypeEnum | undefined) => void,
    criticite: string | TacheCriticiteEnum | undefined, setCriticite: (arg0: string | TacheCriticiteEnum | undefined) => void,
    titre: string | undefined, setTitre: (arg0: string | undefined) => void,
    description: string | undefined, setDescription: (arg0: string | undefined) => void,
    personneAffecteeId: string | undefined, setPersonneAffecteeId: (arg0: string | undefined) => void,
    handleChangeClick: () => void,
    openDetail: boolean, setOpenDetail: (arg0: boolean) => void,
    setChangeTache: (arg0: boolean) => void,
    afficherSupprimes: boolean,
}

export default observer(function ModalTache(props: IMyProps) {
    const { tacheStore } = useStore();
    const { supprimerTacheFeature, filtrerLiensTachesFeature } = tacheStore;
    const [toDelete, setToDelete] = useState(false);
    const [afficheDetails, setAfficheDetails] = useState(false);

    const handleCancel = () => {
        props.setStatut(props.lienTache?.tache?.statut);
        props.setCategorie(props.lienTache?.tache?.categorie);
        props.setType(props.lienTache?.tache?.type);
        props.setCriticite(props.lienTache?.tache?.criticite);
        props.setDescription(props.lienTache?.tache?.description);
        props.setTitre(props.lienTache?.tache?.titre);
        props.setPersonneAffecteeId(props.lienTache?.tache?.personneAffecteeId);

        setToDelete(false);
        props.setChangeTache(false);
        props.setOpenDetail(false);
        setAfficheDetails(false);
    };

    function statutProgress() {
        if (props.personneAffecteeId == undefined && props.statut == TacheStatutEnum.Publie)
            return 0;
        else if (props.personneAffecteeId != undefined && props.statut == TacheStatutEnum.Publie)
            return 1;
        else if (props.personneAffecteeId == undefined && props.statut == TacheStatutEnum.EnCours)
            return 1;
        else if (props.personneAffecteeId != undefined && props.statut == TacheStatutEnum.EnCours)
            return 2;
        else if (props.personneAffecteeId == undefined && props.statut == TacheStatutEnum.EnAttente)
            return 2;
        else if (props.personneAffecteeId != undefined && props.statut == TacheStatutEnum.EnAttente)
            return 3;
        else if (props.personneAffecteeId == undefined && props.statut == TacheStatutEnum.Termine)
            return 3;
        else if (props.personneAffecteeId != undefined && props.statut == TacheStatutEnum.Termine)
            return 4;
        else
            return -1;
    }

    const customDot: StepsProps['progressDot'] = (dot) => (
        <Popover>
            {dot}
        </Popover>
    );

    return (
        <ReturnDiv
            content={
                <Modal
                    open={props.openDetail}
                    width="50%"
                    title={
                        <>
                            <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'right' }}>
                                <Form.Item>
                                    <Space>
                                        <WarningOutlined style={{ color: criticiteItems.find(c => c.label == props.criticite) != undefined ? criticiteItems.find(c => c.label == props.criticite)!["color"] : "black" }} />
                                        <p>{props.criticite}</p>
                                    </Space>
                                </Form.Item>
                                <Form.Item>
                                    <Divider type="vertical" />
                                </Form.Item>
                                <Form.Item>
                                    <Space align="center">
                                        <span style={{
                                            height: "15px",
                                            width: "15px",
                                            backgroundColor: categorieItems.find(c => c.label == props.categorie) != undefined ? categorieItems.find(c => c.label == props.categorie)!["color"] : "black",
                                            borderRadius: "50%",
                                            display: "inline-block"
                                        }} />
                                        <p>{props.categorie}</p>
                                    </Space>
                                </Form.Item>
                                <Form.Item>
                                    <Divider type="vertical" />
                                </Form.Item>
                                <Form.Item>
                                    <p>{props.type}</p>
                                </Form.Item>
                                <Form.Item>
                                    <Divider type="vertical" />
                                </Form.Item>
                                <Form.Item>
                                    <Button shape={BoutonShapeEnum.circle} style={{ borderColor: "darkorange" }} onClick={props.handleChangeClick}>
                                        <EditOutlined style={{ color: "darkorange" }} />
                                    </Button>
                                </Form.Item>
                                <Form.Item>
                                    <BoutonTimer
                                        timer={10}
                                        whileWaiting={setToDelete}
                                        onClick={
                                            () => supprimerTacheFeature(props.lienTache?.tache?.id)
                                                .then(() => {
                                                    const tacheFiltre = new FiltrerLienTacheCommand();
                                                    tacheFiltre.coucheMetierId = props.coucheMetierId;
                                                    tacheFiltre.coucheMetier = props.coucheMetier;
                                                    tacheFiltre.inclureSupprime = props.afficherSupprimes;
                                                    filtrerLiensTachesFeature(tacheFiltre)
                                                        .then(() => {
                                                            props.setLiensTaches(tacheStore.liensTaches);
                                                            handleCancel();
                                                        });
                                                })
                                        }
                                        disabled={undefined} />
                                </Form.Item>
                            </Space>
                            <p>{props.titre}</p>
                        </>
                    }
                    onCancel={handleCancel}
                    closable={false}
                    footer={[
                        <>
                            {afficheDetails ?
                                <>
                                    <Button type="text" onClick={() => setAfficheDetails(false)}><CaretUpOutlined /></Button>
                                    <Form.Item>
                                        <div style={{ textAlign: "start", backgroundColor: "lightGray", padding: "5%", border: "solid 0.5px gray" }}>
                                            <p>ApplicationId : {props.lienTache?.tache?.id}</p>
                                            <p>ModuleId : {props.lienTache?.tache?.moduleId}</p>
                                            <p>Date de creation : {props.lienTache?.creationDate.toString()}</p>
                                            <p>Date de derniere modification : {props.lienTache?.modificationDate.toString()}</p>
                                            <p>Date de suppression : {props.lienTache?.suppressionDate?.toString()}</p>
                                            <p>Creation user : {props.lienTache?.creationUserId}</p>
                                            <p>Suppression user : {props.lienTache?.suppressionUserId}</p>
                                            <p>Est supprime : {props.lienTache?.estSupprime}</p>
                                            <p>Suppression token : {props.lienTache?.suppressionToken}</p>
                                        </div>
                                    </Form.Item>
                                </>
                                : <Button type="text" onClick={() => setAfficheDetails(true)}><CaretDownOutlined /></Button>
                            }
                        </>
                    ]}
                >
                    <Form.Item>
                        {props.description}
                    </Form.Item>
                    <Form.Item style={{ color: "gray" }}>
                        Affectee a : {props.lienTache?.tache?.id == undefined || props.personneAffecteeId == undefined ? "Personne" : users[props.personneAffecteeId]}
                    </Form.Item>
                    <Steps
                        current={statutProgress()}
                        progressDot={customDot}
                        items={
                            props.lienTache?.tache?.personneAffecteeId != undefined ?
                                [
                                    {
                                        title: 'Publie',
                                        subTitle: props.lienTache?.tache?.publicationDate?.toString().substr(0, 10)
                                    },
                                    {
                                        title: 'Affecte',
                                        subTitle: props.lienTache?.tache?.affectationDate?.toString().substr(0, 10) == null ? <br /> : props.lienTache?.tache?.affectationDate?.toString().substr(0, 10),
                                    },
                                    {
                                        title: 'En Cours',
                                        subTitle: props.lienTache?.tache?.debutTraitementDate?.toString().substr(0, 10) == null ? <br /> : props.lienTache?.tache?.debutTraitementDate?.toString().substr(0, 10),
                                    },
                                    {
                                        title: 'En Attente',
                                    },
                                    {
                                        title: 'Termine',
                                        description: props.lienTache?.tache?.finTraitementDate?.toString().substr(0, 10) == null ? <br /> : props.lienTache?.tache?.finTraitementDate?.toString().substr(0, 10),
                                    }
                                ]
                                : [
                                    {
                                        title: 'Publie',
                                        subTitle: props.lienTache?.tache?.publicationDate?.toString().substr(0, 10)
                                    },
                                    {
                                        title: 'En Cours',
                                        subTitle: props.lienTache?.tache?.debutTraitementDate?.toString().substr(0, 10) == null ? <br /> : props.lienTache?.tache?.debutTraitementDate?.toString().substr(0, 10),
                                    },
                                    {
                                        title: 'En Attente',
                                    },
                                    {
                                        title: 'Termine',
                                        description: props.lienTache?.tache?.finTraitementDate?.toString().substr(0, 10) == null ? <br /> : props.lienTache?.tache?.finTraitementDate?.toString().substr(0, 10),
                                    }
                                ]
                        }
                    />
                </Modal>
            }
        />
    );
});


import { CaretDownOutlined, CaretUpOutlined, EditOutlined, WarningOutlined } from "@ant-design/icons";
import { Button, Divider, Form, Modal, Popover, Space, Steps, StepsProps } from "antd";
import { useState } from "react";
import { LienTache } from "../../app/models/taches/LienTache";
import { categorieItems } from '../../app/models/taches/TacheCategorie';
import { criticiteItems } from '../../app/models/taches/TacheCriticite';
import { users } from '../../app/models/Users';
import { useStore } from "../../app/stores/Store";
import TimerButton from "../composants/TimerButton";

interface IMyProps {
    majRender: (liens: LienTache[]) => void, afficherSupprimes: boolean, coucheMetier, coucheMetierId, lienTache: LienTache, openDetail: boolean, setChangeTache, setOpenDetail, handleChangeClick,
    statut, setStatut, categorie, setCategorie, type, setType, criticite, setCriticite, description, setDescription, titre, setTitre, personneAffecteeId, setPersonneAffecteeId
}

const ModalTache: React.FC = (props: IMyProps) => {
    const { tacheStore } = useStore();
    const { modifierTacheFeature, supprimerTacheFeature, filtrerTachesFeature } = tacheStore;
    const [toDelete, setToDelete] = useState(false);
    //const [changeTache, setChangeTache] = useState(false);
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
        if (props.personneAffecteeId == undefined && props.statut == "Publie")
            return 0
        else if (props.personneAffecteeId != undefined && props.statut == "Publie")
            return 1
        else if (props.personneAffecteeId == undefined && props.statut == "EnCours")
            return 1
        else if (props.personneAffecteeId != undefined && props.statut == "EnCours")
            return 2
        else if (props.personneAffecteeId == undefined && props.statut == "EnAttente")
            return 2
        else if (props.personneAffecteeId != undefined && props.statut == "EnAttente")
            return 3
        else if (props.personneAffecteeId == undefined && props.statut == "Termine")
            return 3
        else if (props.personneAffecteeId != undefined && props.statut == "Termine")
            return 4
        else
            return -1
    }

    const customDot: StepsProps['progressDot'] = (dot) => (
        <Popover>
            {dot}
        </Popover>
    );

    return (
        <>
            <Modal
                open={props.openDetail}
                //afterOpenChange={handleCancel}
                width="750px"
                title={
                    <>
                        <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'right' }}>
                            <Form.Item>
                                <Space>
                                    <WarningOutlined style={{ color: criticiteItems.find(c => c.label == props.criticite) != undefined ? criticiteItems.find(c => c.label == props.criticite)["color"] : "black" }} />
                                    <p style={{ padding: "5px" }}>{props.criticite}</p>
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
                                        backgroundColor: categorieItems.find(c => c.label == props.categorie) != undefined ? categorieItems.find(c => c.label == props.categorie)["color"] : "black",
                                        borderRadius: "50%",
                                        display: "inline-block"
                                    }}></span>
                                    <p style={{ padding: "5px" }}>{props.categorie}</p>
                                </Space>
                            </Form.Item>
                            <Form.Item>
                                <Divider type="vertical" />
                            </Form.Item>
                            <Form.Item>
                                <p style={{ padding: "5px" }}>{props.type}</p>
                            </Form.Item>
                            <Form.Item>
                                <Divider type="vertical" />
                            </Form.Item>
                            <Form.Item>
                                <Button shape="circle" style={{ borderColor: "darkorange" }} onClick={props.handleChangeClick}>
                                    <EditOutlined style={{ color: "darkorange" }} />
                                </Button>
                            </Form.Item>
                            <Form.Item>
                                <TimerButton timer={10} whileWaiting={setToDelete} onClick={() => supprimerTacheFeature(props.lienTache?.tache?.id)
                                    .then(() => {
                                        filtrerTachesFeature("CoucheMetierId=" + props.coucheMetierId + "&CoucheMetier=" + props.coucheMetier + "&InclureSupprime=" + props.afficherSupprimes)
                                            .then(() => {
                                                props.majRender(tacheStore.liensTaches!);
                                                handleCancel();
                                            });
                                    })} disabled={undefined}
                                />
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
                            <Button type="text" onClick={() => setAfficheDetails(false)}><CaretUpOutlined /></Button>
                            : <Button type="text" onClick={() => setAfficheDetails(true)}><CaretDownOutlined /></Button>
                        }
                        {afficheDetails ?
                            <Form.Item>
                                <div style={{ textAlign: "start", backgroundColor: "lightGray", padding: "10px", border: "solid 0.5px gray" }}>
                                    <p>ApplicationId : {props.lienTache?.tache?.id}</p>
                                    <p>ModuleId : {props.lienTache?.tache?.moduleId}</p>
                                    <p>Date de creation : {props.lienTache?.creationDate}</p>
                                    <p>Date de derniere modification : {props.lienTache?.modificationDate}</p>
                                    <p>Date de suppression : {props.lienTache?.suppressionDate}</p>
                                    <p>Creation user : {props.lienTache?.creationUserId}</p>
                                    <p>Suppression user : {props.lienTache?.suppressionUserId}</p>
                                    <p>Est supprime : {props.lienTache?.estSupprime}</p>
                                    <p>Suppression token : {props.lienTache?.suppressionToken}</p>
                                </div>
                            </Form.Item>
                            :
                            <></>
                        }
                    </>
                ]}
            >
                <Form.Item>
                    {props.description}
                </Form.Item>
                <Form.Item style={{ color: "gray" }}>
                    Affectee a : {props.lienTache?.tache?.id == undefined ? "Personne" : users[props.personneAffecteeId] /*userIdsMenuProps.items.find(e => e.value == props.lienTache?.tache?.id)?.label*/}
                </Form.Item>
                <Steps
                    current={statutProgress()}
                    progressDot={customDot}
                    items={[
                        {
                            title: 'Publie',
                            subTitle: props.lienTache?.tache?.publicationDate?.substr(0, 10)
                        },
                        props.lienTache?.tache?.personneAffecteeId != undefined ?
                            {
                                title: 'Affecte',
                                subTitle: props.lienTache?.tache?.affectationDate?.substr(0, 10) == null ? <br /> : props.lienTache?.tache?.affectationDate?.substr(0, 10),

                            }
                            : null,
                        {
                            title: 'En Cours',
                            subTitle: props.lienTache?.tache?.debutTraitementDate?.substr(0, 10) == null ? <br /> : props.lienTache?.tache?.debutTraitementDate?.substr(0, 10),
                        },
                        {
                            title: 'En Attente',
                        },
                        {
                            title: 'Termine',
                            description: props.lienTache?.tache?.finTraitementDate?.substr(0, 10) == null ? <br /> : props.lienTache?.tache?.finTraitementDate?.substr(0, 10),
                        },
                    ]}
                />
            </Modal>
        </>
    );
};

export default ModalTache;


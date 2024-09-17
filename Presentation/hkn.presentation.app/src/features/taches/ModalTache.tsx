import { CheckOutlined, CloseOutlined, DeleteOutlined, DownOutlined, EditOutlined, WarningOutlined } from "@ant-design/icons";
import { Button, Divider, Dropdown, Form, Input, message, Modal, Popover, Radio, Space, Steps, StepsProps } from "antd";
import { SetStateAction, useEffect, useState } from "react";
import { useStore } from "../../app/stores/Store";
import TimerButton from "../notes/TimerButton";
import { LienTache } from "../../app/models/taches/LienTache";
import TextArea from "antd/es/input/TextArea";

interface IMyProps { functionMaj: (liens: LienTache[]) => void, afficherSupprimes: boolean, lienTache: LienTache, openModal: boolean, setOpenModal , categorieItems: any, categorieColors, typeItems, criticiteItems, criticiteColors }

const ModalTache: React.FC = (props: IMyProps) => {
    const { tacheStore } = useStore();
    const { loadTache, updateTache, deleteTache, listAllTaches, publishTache, restoreTache } = tacheStore;
    const [loading, setLoading] = useState(false);
    const [toDelete, setToDelete] = useState(false);
    const [changeTache, setChangeTache] = useState(false);
    //const [open, setOpen] = useState(false);

    const [statut, setStatut] = useState(props.lienTache?.tache?.statut);
    const [categorie, setCategorie] = useState(props.lienTache?.tache?.categorie);
    const [type, setType] = useState(props.lienTache?.tache?.type);
    const [criticite, setCriticite] = useState(props.lienTache?.tache?.criticite);
    const [description, setDescription] = useState(props.lienTache?.tache?.description);
    const [titre, setTitre] = useState(props.lienTache?.tache?.titre);
    const [personneAffecteeId, setPersonneAffecteeId] = useState(props.lienTache?.tache?.personneAffecteeId);

    const userIds = ({
        "3FA85F64-5717-4562-B3FC-2C963F66AFA6": "Jaques",
        "01eea2bd-89f8-4d7b-92cd-1fce8ddd7208": "Daniel",
        "5169E99E-28A5-4D37-C5F0-08DC91D72B61": "Harry",
        "562c1772-06aa-4121-b8cb-692fb72f7229": "Cover",
        "076193ee-adc0-4c1d-8f85-2e9ac8c5a047": "Jean",
        "0beafe91-5fa7-4883-b9b2-3db519260eba": "Peuplu"
    });
    const userIdss = ([
        { value: "3FA85F64-5717-4562-B3FC-2C963F66AFA6", label: "Jaques" },
        { value: "01eea2bd-89f8-4d7b-92cd-1fce8ddd7208", label:"Daniel"},
        { value: "5169E99E-28A5-4D37-C5F0-08DC91D72B61", label: "Harry"},
        { value: "562c1772-06aa-4121-b8cb-692fb72f7229", label: "Cover" },
        { value: "076193ee-adc0-4c1d-8f85-2e9ac8c5a047", label: "Jean" },
        { value: "0beafe91-5fa7-4883-b9b2-3db519260eba", label: "Peuplu" }
    ]);

    const userIdsMenuProps = {
        items: userIdss,
        //onClick: handleCriticiteMenuClick,
    };

    const handleTypeMenuClick = (e: { key: SetStateAction<string>; }) => {
        setType(e.key);
        message.info('Vous avez selectionne le type ' + e.key);
    };
    const typeMenuProps = {
        items: props.typeItems,
        onClick: handleTypeMenuClick,
    };

    const handleCategorieMenuClick = (e: { key: SetStateAction<string>; }) => {
        setCategorie(e.key);
        message.info('Vous avez selectionne la categorie ' + e.key);
    };
    const categorieMenuProps = {
        items: props.categorieItems,
        onClick: handleCategorieMenuClick,
    };

    const handleCriticiteMenuClick = (e: { key: SetStateAction<string>; }) => {
        setCriticite(e.key);
        message.info('Vous avez selectionne le niveau de criticite ' + e.key);
    };
    const criticiteMenuProps = {
        items: props.criticiteItems,
        onClick: handleCriticiteMenuClick,
    };

    const handleTitreChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        setTitre(event.currentTarget.value);
        console.log(titre);
    }

    const handleDescriptionChange = (event: React.ChangeEvent<HTMLTextAreaElement>) => {
        setDescription(event.currentTarget.value);
    }

    const handleOk = () => {
        setLoading(true);
        setTimeout(() => {
            setLoading(false);
            props.setOpenModal(false);
        }, 3000);
    };

    const handleCancel = () => {
        props.setOpenModal(false);
        setChangeTache(false);
    };

    const handleChangeClick = () => {
        setStatut(props.lienTache?.tache?.statut);
        setCategorie(props.lienTache?.tache?.categorie);
        setType(props.lienTache?.tache?.type);
        setCriticite(props.lienTache?.tache?.criticite);
        setDescription(props.lienTache?.tache?.description);
        setTitre(props.lienTache?.tache?.titre);
        setPersonneAffecteeId(props.lienTache?.tache?.personneAffecteeId);
        setChangeTache(true);
    };

    const handleChangeCancel = () => {
        setStatut(props.lienTache?.tache?.statut);
        setCategorie(props.lienTache?.tache?.categorie);
        setType(props.lienTache?.tache?.type);
        setCriticite(props.lienTache?.tache?.criticite);
        setDescription(props.lienTache?.tache?.description);
        setTitre(props.lienTache?.tache?.titre);
        setPersonneAffecteeId(props.lienTache?.tache?.personneAffecteeId);
        setChangeTache(false);
    };

    function statutProgress() {
        if (props.lienTache?.tache?.statut == "Publie")
            return 0
        else if (props.lienTache?.tache?.statut == "EnCours")
            return 1
        else if (props.lienTache?.tache?.statut == "EnAttente")
            return 2
        else if (props.lienTache?.tache?.statut == "Termine")
            return 3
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
                open={props.openModal}
                width="750px"
                title={
                    <>
                        <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'right' }}>
                            {changeTache ?
                                <Form.Item>
                                    <Dropdown menu={
                                        {
                                            items: [
                                                { value: 'Publie', label: 'Publie', disabled: statut == "Termine" || statut == "EnCours" || statut == "EnAttente" },
                                                { value: 'EnCours', label: 'En Cours', disabled: statut == "Termine" || statut == "Brouillon" },
                                                { value: 'EnAttente', label: 'En Attente', disabled: statut == "Termine" || statut == "Brouillon" || statut == "Publie" },
                                                { value: 'Termine', label: 'Termine', disabled: statut == "Brouillon" || statut == "Publie" }
                                            ]
                                        }
                                    }>
                                        <Button value={statut}>
                                            <Space>
                                                {statut}
                                                <DownOutlined />
                                            </Space>
                                        </Button>
                                    </Dropdown>
                                </Form.Item>
                                :
                                <></>
                            }
                            <Form.Item>
                                <Divider type="vertical" />
                            </Form.Item>
                            {changeTache ?
                                <Form.Item>
                                    <Dropdown menu={criticiteMenuProps}>
                                        <Button value={criticite}>
                                            <Space>
                                                {criticite}
                                                <DownOutlined />
                                            </Space>
                                        </Button>
                                    </Dropdown>
                                </Form.Item>
                                :
                                <Form.Item>
                                    <Space>
                                        <WarningOutlined style={{ color: props.criticiteColors[criticite] }} />
                                        <p style={{ padding: "5px" }}>{criticite}</p>
                                    </Space>
                                </Form.Item>
                            }
                            <Form.Item>
                                <Divider type="vertical" />
                            </Form.Item>
                            {changeTache ?
                                <Form.Item>
                                    <Dropdown menu={categorieMenuProps}>
                                        <Button value={categorie}>
                                            <Space>
                                                {categorie}
                                                <DownOutlined />
                                            </Space>
                                        </Button>
                                    </Dropdown>
                                </Form.Item>
                                :
                                <Form.Item>
                                    <Space align="center">
                                        <span style={{
                                            height: "15px",
                                            width: "15px",
                                            backgroundColor: props.categorieColors[categorie],
                                            borderRadius: "50%",
                                            display: "inline-block"
                                        }}></span>
                                        <p style={{ padding: "5px" }}>{categorie}</p>
                                    </Space>
                                </Form.Item>
                            }
                            <Form.Item>
                                <Divider type="vertical" />
                            </Form.Item>
                            {changeTache ?
                                <Form.Item>
                                    <Dropdown menu={typeMenuProps}>
                                        <Button value={type}>
                                            <Space>
                                                {type}
                                                <DownOutlined />
                                            </Space>
                                        </Button>
                                    </Dropdown>
                                </Form.Item>
                                :
                                <Form.Item>
                                    <p style={{ padding: "5px" }}>{type}</p>
                                </Form.Item>
                            }
                            <Form.Item>
                                <Divider type="vertical" />
                            </Form.Item>
                            {changeTache ?
                                <Form.Item>
                                    <Button shape="circle" style={{ borderColor: "green" }} /*onClick={creerTache}*/>
                                        <CheckOutlined style={{ color: "green" }} />
                                    </Button>
                                </Form.Item>
                                :
                                <Form.Item>
                                    <Button shape="circle" style={{ borderColor: "darkorange" }} onClick={() => handleChangeClick()}>
                                        <EditOutlined style={{ color: "darkorange" }} />
                                    </Button>
                                </Form.Item>
                            }
                            {changeTache ?
                                <Form.Item>
                                    <Button shape="circle" style={{ borderColor: "gray" }} onClick={() => handleChangeCancel()}>
                                        <CloseOutlined style={{ color: "gray" }} />
                                    </Button>
                                </Form.Item>
                                :
                                <Form.Item>
                                    <TimerButton timer={10} whileWaiting={setToDelete} onClick={() =>
                                        deleteTache(props.lienTache?.tache?.id)
                                        .then(() => {
                                            listAllTaches(props.afficherSupprimes)
                                                .then(() => {
                                                    props.functionMaj(tacheStore.liensTaches!);
                                                    setToDelete(false);
                                                })
                                        })}
                                    />
                                </Form.Item>
                            }
                        </Space>
                        {changeTache ?
                            <>
                                <Form.Item>
                                    <Input disabled={props.lienTache?.estSupprime || toDelete} maxLength={100} onChange={handleTitreChange} value={titre} />
                                </Form.Item>
                            </>
                            :
                            <p>{titre}</p>
                        }
                    </>
                }
                onOk={handleOk}
                onCancel={handleCancel}
                closable={false}
                footer={[
                    <>
                        <Steps
                            current={statutProgress()}
                            progressDot={customDot}
                            items={[
                                {
                                    title: 'Publie',
                                    subTitle: props.lienTache?.tache?.publicationDate?.substr(0,10)
                                },
                                {
                                    title: 'En Cours',
                                    subTitle: props.lienTache?.tache?.debutTraitementDate?.substr(0, 10) == null ? <br/> : props.lienTache?.tache?.affectationDate?.substr(0, 10),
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
                        
                    </>
                ]}
            >
                {changeTache?
                    <>
                        <Form.Item>
                            <TextArea showCount disabled={props.lienTache?.estSupprime || toDelete} maxLength={200} rows={4} onChange={handleDescriptionChange} value={description} />
                        </Form.Item>
                    </>
                    :
                    <Form.Item>
                        {description}
                    </Form.Item>
                }
                {changeTache ?
                    <>
                        <Form.Item>
                            <Space>
                                <p>Affectation : </p>
                                <Dropdown menu={userIdsMenuProps}>
                                    <Button value={personneAffecteeId/*props.lienTache?.tache?.id == undefined ? "" : userIds[props.lienTache?.tache?.id]/*userIdsMenuProps.items.find(e => e.value == props.lienTache?.tache?.id)?.label*/}>
                                        <Space>
                                            {userIdsMenuProps.items.find(e => e.value == personneAffecteeId)?.label}
                                            <DownOutlined />
                                        </Space>
                                    </Button>
                                </Dropdown>
                            </Space>
                        </Form.Item>
                    </>
                    :
                    <Form.Item style={{color: "gray"}}>
                        Affectee a : {props.lienTache?.tache?.id == undefined ? "Personne" : userIds[personneAffecteeId] /*userIdsMenuProps.items.find(e => e.value == props.lienTache?.tache?.id)?.label*/}
                    </Form.Item>
                }
            </Modal>
        </>
    );
};

export default ModalTache;
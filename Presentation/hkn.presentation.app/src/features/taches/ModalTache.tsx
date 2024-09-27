import { CaretDownOutlined, CaretUpOutlined, CheckOutlined, CloseOutlined, DownOutlined, EditOutlined, WarningOutlined } from "@ant-design/icons";
import { Button, Divider, Dropdown, Form, Input, message, Modal, Popover, Space, Steps, StepsProps } from "antd";
import TextArea from "antd/es/input/TextArea";
import { SetStateAction, useState } from "react";
import { LienTache } from "../../app/models/taches/LienTache";
import { ModifierTacheCommand, Tache } from "../../app/models/taches/Tache";
import { useStore } from "../../app/stores/Store";
import TimerButton from "../Composants/TimerButton";
import { criticiteItems } from '../../app/models/taches/TacheCriticite'
import { categorieItems } from '../../app/models/taches/TacheCategorie'
import { typeItems } from '../../app/models/taches/TacheType'
import { users } from '../../app/models/Users'

interface IMyProps { majRender: (liens: LienTache[]) => void, setLocalLienTache, afficherSupprimes: boolean, lienTache: LienTache, openModal: boolean, setOpenModal }

const ModalTache: React.FC = (props: IMyProps) => {
    const { tacheStore } = useStore();
    const { loadTache, updateTache, deleteTache, listAllTaches, publishTache, restoreTache } = tacheStore;
    const [toDelete, setToDelete] = useState(false);
    const [changeTache, setChangeTache] = useState(false);
    const [afficheDetails, setAfficheDetails] = useState(false);

    const [statut, setStatut] = useState(props.lienTache?.tache?.statut);
    const [categorie, setCategorie] = useState(props.lienTache?.tache?.categorie);
    const [type, setType] = useState(props.lienTache?.tache?.type);
    const [criticite, setCriticite] = useState(props.lienTache?.tache?.criticite);
    const [description, setDescription] = useState(props.lienTache?.tache?.description);
    const [titre, setTitre] = useState(props.lienTache?.tache?.titre);
    const [personneAffecteeId, setPersonneAffecteeId] = useState(props.lienTache?.tache?.personneAffecteeId);

    const userIds = ([
        { value: "3fa85f64-5717-4562-b3fc-2c963f66afa6", key: "3fa85f64-5717-4562-b3fc-2c963f66afa6", label: "Jaques" },
        { value: "01eea2bd-89f8-4d7b-92cd-1fce8ddd7208", key: "01eea2bd-89f8-4d7b-92cd-1fce8ddd7208", label:"Daniel"},
        { value: "5169e99e-28a5-4d37-c5f0-08dc91d72b61", key: "5169e99e-28a5-4d37-c5f0-08dc91d72b61", label: "Harry"},
        { value: "562c1772-06aa-4121-b8cb-692fb72f7229", key: "562c1772-06aa-4121-b8cb-692fb72f7229", label: "Cover" },
        { value: "076193ee-adc0-4c1d-8f85-2e9ac8c5a047", key: "076193ee-adc0-4c1d-8f85-2e9ac8c5a047", label: "Jean" },
        { value: "0beafe91-5fa7-4883-b9b2-3db519260eba", key: "0beafe91-5fa7-4883-b9b2-3db519260eba", label: "Peuplu" }
    ]);

    const handleUserIdsMenuClick = (e: { key: SetStateAction<string>; }) => {
        setPersonneAffecteeId(e.key);
    };
    const userIdsMenuProps = {
        items: userIds,
        onClick: handleUserIdsMenuClick,
    };

    const handleStatutMenuClick = (e: { key: SetStateAction<string>; }) => {
        setStatut(e.key);
        message.info('Vous avez selectionne le statut ' + e.key);
    };
    const statutMenuProps = {
        items: [
            { value: 'Publie', label: 'Publie', key: 'Publie', disabled: props.lienTache?.tache?.statut == "Termine" || props.lienTache?.tache?.statut == "EnCours" || props.lienTache?.tache?.statut == "EnAttente" },
            { value: 'EnCours', label: 'En Cours', key: 'EnCours', disabled: props.lienTache?.tache?.statut == "Termine" || props.lienTache?.tache?.statut == "Brouillon" },
            { value: 'EnAttente', label: 'En Attente', key: 'EnAttente', disabled: props.lienTache?.tache?.statut == "Termine" || props.lienTache?.tache?.statut == "Brouillon" || props.lienTache?.tache?.statut == "Publie" },
            { value: 'Termine', label: 'Termine', key: 'Termine', disabled: props.lienTache?.tache?.statut == "Brouillon" || props.lienTache?.tache?.statut == "Publie" }
        ],
        onClick: handleStatutMenuClick,
    };

    const handleTypeMenuClick = (e: { key: SetStateAction<string>; }) => {
        setType(e.key);
        message.info('Vous avez selectionne le type ' + e.key);
    };
    const typeMenuProps = {
        items: typeItems,
        onClick: handleTypeMenuClick,
    };

    const handleCategorieMenuClick = (e: { key: SetStateAction<string>; }) => {
        setCategorie(e.key);
        message.info('Vous avez selectionne la categorie ' + e.key);
    };
    const categorieMenuProps = {
        items: categorieItems,
        onClick: handleCategorieMenuClick,
    };

    const handleCriticiteMenuClick = (e: { key: SetStateAction<string>; }) => {
        setCriticite(e.key);
        message.info('Vous avez selectionne le niveau de criticite ' + e.key);
    };
    const criticiteMenuProps = {
        items: criticiteItems,
        onClick: handleCriticiteMenuClick,
    };

    const handleTitreChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        setTitre(event.currentTarget.value);
        console.log(titre);
    }

    const handleDescriptionChange = (event: React.ChangeEvent<HTMLTextAreaElement>) => {
        setDescription(event.currentTarget.value);
    }

    const handleCancel = () => {
        setToDelete(false);
        setChangeTache(false);
        props.setOpenModal(false);
        setAfficheDetails(false);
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

    const handleChangeValidate = () => {
        const updatedTache = new Tache(props.lienTache?.tache);
        updatedTache.statut = statut;
        updatedTache.categorie = categorie;
        updatedTache.type = type;
        updatedTache.criticite = criticite;
        updatedTache.description = description;
        updatedTache.titre = titre;
        updatedTache.personneAffecteeId = personneAffecteeId;
        const command = new ModifierTacheCommand();
        command.tache = updatedTache;
        updateTache(command)
        .then(() => {
            message.info('Tache mise a jour');
            props.setLocalLienTache(tacheStore.lienTache);
            listAllTaches(props.afficherSupprimes)
            .then(() => {
                props.majRender(tacheStore.liensTaches!);
                setChangeTache(false);
                props.setOpenModal(false);
            })
        });
    };

    function statutProgress() {
        if (personneAffecteeId == undefined && statut == "Publie")
            return 0
        else if (personneAffecteeId != undefined && statut == "Publie")
            return 1
        else if (personneAffecteeId == undefined && statut == "EnCours")
            return 1
        else if (personneAffecteeId != undefined && statut == "EnCours")
            return 2
        else if (personneAffecteeId == undefined && statut == "EnAttente")
            return 2
        else if (personneAffecteeId != undefined && statut == "EnAttente")
            return 3
        else if (personneAffecteeId == undefined && statut == "Termine")
            return 3
        else if (personneAffecteeId != undefined && statut == "Termine")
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
                open={props.openModal}
                afterOpenChange={handleChangeCancel}
                width="750px"
                title={
                    <>
                        <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'right' }}>
                            {changeTache ?
                                <Form.Item>
                                    <Dropdown menu={statutMenuProps}>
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
                                        <WarningOutlined style={{ color: criticiteItems.find(c => c.label == criticite)  != undefined ? criticiteItems.find(c => c.label == criticite)["color"] : "black"}} />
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
                                            backgroundColor: categorieItems.find(c => c.label == categorie) != undefined ? categorieItems.find(c => c.label == categorie)["color"] : "black",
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
                                    <Button shape="circle" style={{ borderColor: "green" }} onClick={handleChangeValidate}>
                                        <CheckOutlined style={{ color: "green" }} />
                                    </Button>
                                </Form.Item>
                                :
                                <Form.Item>
                                    <Button shape="circle" style={{ borderColor: "darkorange" }} onClick={handleChangeClick}>
                                        <EditOutlined style={{ color: "darkorange" }} />
                                    </Button>
                                </Form.Item>
                            }
                            {changeTache ?
                                <Form.Item>
                                    <Button shape="circle" style={{ borderColor: "gray" }} onClick={handleChangeCancel}>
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
                                                props.majRender(tacheStore.liensTaches!);
                                                handleCancel();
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
                        Affectee a : {props.lienTache?.tache?.id == undefined ? "Personne" : users[personneAffecteeId] /*userIdsMenuProps.items.find(e => e.value == props.lienTache?.tache?.id)?.label*/}
                    </Form.Item>
                }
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


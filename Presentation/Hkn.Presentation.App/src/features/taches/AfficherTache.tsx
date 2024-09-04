/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, DownOutlined, EyeOutlined, UndoOutlined, WarningOutlined } from "@ant-design/icons";
import { Button, Card, Dropdown, Flex, Form, Input, message, Space } from 'antd';
import { observer } from "mobx-react-lite";
import { SetStateAction, useEffect, useState } from "react";
import { LienTache } from "../../app/models/taches/LienTache";
import { ModifierTacheCommand, Tache } from "../../app/models/taches/Tache";
import { TacheCriticite } from "../../app/models/taches/TacheCriticite";
import { useStore } from "../../app/stores/Store";
import TimerButton from "../notes/TimerButton";
import { TacheCategorie } from "../../app/models/taches/TacheCategorie";
import { TacheType } from "../../app/models/taches/TacheType";



const { TextArea } = Input;

interface IMyProps { idTache: string, isDeleted: boolean, afficherSupprimes: boolean, categorieItems, categorieColors, criticiteItems, typeItems, functionMaj: (liens: LienTache[]) => void }

export default observer(function AfficherTache(props: IMyProps) {

    const { tacheStore } = useStore();
    const { loadTache, updateTache, deleteTache, listAllTaches, publishTache, restoreTache } = tacheStore;
    const id = props.idTache;
    const [isDeleted, setIsDeleted] = useState(props.isDeleted);
    const [toDelete, setToDelete] = useState(false);
    const [localTache, setLocalTache] = useState(tacheStore.tache);

    const [changeTache, setChangeTache] = useState(false)
    const [personneAffecteeId, setPersonneAffecteeId] = useState(tacheStore.tache?.personneAffecteeId)
    const [titre, setTitre] = useState(tacheStore.tache?.titre);
    const [description, setDescription] = useState(tacheStore.tache?.description);
    const [statut, setStatut] = useState(tacheStore.tache?.statut);
    const [criticite, setCriticite] = useState(tacheStore.tache?.criticite);
    const [type, setType] = useState(tacheStore.tache?.type);
    const [categorie, setCategorie] = useState(tacheStore.tache?.categorie);


    const handleCriticiteMenuClick = (e: { key: SetStateAction<string>; }) => {
        const updatedTache = new Tache(localTache);
        updatedTache.criticite = TacheCriticite[e.key! as keyof typeof TacheCriticite]!;

        const command = new ModifierTacheCommand();
        command.tache = updatedTache;
        updateTache(command)
            .then(() => {
                setLocalTache(tacheStore.tache);
                setCriticite(tacheStore.tache?.criticite);
                message.info('Le niveau de criticite est passe a ' + e.key);
            });
    };
    const criticiteMenuProps = {
        items: props.criticiteItems,
        onClick: handleCriticiteMenuClick,
    };

    const handleCategorieMenuClick = (e: { key: SetStateAction<string>; }) => {
        const updatedTache = new Tache(localTache);
        updatedTache.categorie = TacheCategorie[e.key! as keyof typeof TacheCategorie]!;

        const command = new ModifierTacheCommand();
        command.tache = updatedTache;
        updateTache(command)
            .then(() => {
                setLocalTache(tacheStore.tache);
                setCategorie(tacheStore.tache?.categorie);
                message.info('Vous avez selectionne le niveau de categorie ' + e.key);
            });
    };
    const categorieMenuProps = {
        items: props.categorieItems,
        onClick: handleCategorieMenuClick,
    };

    const handleTypeMenuClick = (e: { key: SetStateAction<string>; }) => {
        const updatedTache = new Tache(localTache);
        updatedTache.type = TacheType[e.key! as keyof typeof TacheType]!;

        const command = new ModifierTacheCommand();
        command.tache = updatedTache;
        updateTache(command)
            .then(() => {
                setLocalTache(tacheStore.tache);
                setType(tacheStore.tache?.type);
                message.info('Vous avez selectionne le niveau de type ' + e.key);
            });
    };
    const typeMenuProps = {
        items: props.typeItems,
        onClick: handleTypeMenuClick,
    };

    const handleDescriptionChange = (event: React.ChangeEvent<HTMLTextAreaElement>) => {
        setDescription(event.currentTarget.value);
    }

    const validerDescriptionChange = () => {
        console.log(description);
        const updatedTache = new Tache(localTache);
        updatedTache.description = description!;

        const command = new ModifierTacheCommand();
        command.tache = updatedTache;
        updateTache(command)
            .then(() => {
                setLocalTache(tacheStore.tache);
                setDescription(tacheStore.tache?.description);
                setChangeTache(false);
            });
    }

    useEffect(() => {
        if (id)
            loadTache(id)
                .then(() => {
                    console.log(tacheStore.tache);
                    setLocalTache(tacheStore.tache);
                    setPersonneAffecteeId(tacheStore.tache?.personneAffecteeId);
                    setTitre(tacheStore.tache?.titre);
                    setDescription(tacheStore.tache?.description);
                    setStatut(tacheStore.tache?.statut);
                    setCriticite(tacheStore.tache?.criticite);
                    setType(tacheStore.tache?.type);
                    setCategorie(tacheStore.tache?.categorie);
                    setIsDeleted(props.isDeleted);
                })

    }, [id, loadTache])

    return (
        <>
            <Form
                name="layout-multiple-horizontal"
                layout="horizontal"
                style={{ maxWidth: 600 }}
                labelCol={{
                    span: 4,
                }}
                wrapperCol={{
                    span: 24,
                }}
            >
                <Card
                    hoverable={!isDeleted && !toDelete}
                    size="small"
                    style={{
                        width: 800,
                        cursor: isDeleted || toDelete ? "not-allowed" : "default"
                    }}
                    title={
                        //<Flex gap="middle" justify="flex-end">
                        <Flex align="center">
                            <span>{titre}</span>
                            <Space direction="horizontal" style={{ width: '100%', justifyContent: 'right', alignItems: 'flex-end', paddingTop: "10px" }}>
                            <Form.Item>
                                <Dropdown menu={criticiteMenuProps} disabled={isDeleted || toDelete}>
                                    <Button value={criticite}>
                                        <Space>
                                            <WarningOutlined style={{ color: props.criticiteItems.find(e => e.key == criticite)?.icon.props.style.color }} />
                                            {criticite?.toString().substr(0,3)}
                                            <DownOutlined />
                                        </Space>
                                    </Button>
                                </Dropdown>
                            </Form.Item>
                            <Form.Item>
                                <Dropdown menu={categorieMenuProps} disabled={isDeleted || toDelete}>
                                    <Button value={categorie}>
                                        <Space>
                                                <span style={{
                                                    height: "15px",
                                                    width: "15px",
                                                    backgroundColor: props.categorieColors[categorie!],
                                                    borderRadius: "50%",
                                                    display: "inline-block"
                                                }}></span>
                                                {categorie?.toString().substr(0, 3)}
                                            <DownOutlined />
                                        </Space>
                                    </Button>
                                </Dropdown>
                            </Form.Item>
                            <Form.Item>
                                    <Dropdown menu={typeMenuProps} disabled={isDeleted || toDelete}>
                                        <Button value={type}>
                                        <Space>
                                                {type?.toString().substr(0, 3)}
                                            <DownOutlined />
                                        </Space>
                                    </Button>
                                </Dropdown>
                            </Form.Item>
                            {localTache?.statut == 'Brouillon' ?
                                <Form.Item>
                                    <Button size="middle" disabled={isDeleted || toDelete} shape="circle" style={{ borderColor: "green" }} onClick={() =>
                                        publishTache(localTache.id)
                                            .then(() => {
                                                setLocalTache(tacheStore.tache);
                                            })}
                                    >
                                        <CheckOutlined style={{ color: 'green' }} />
                                    </Button>
                                </Form.Item>
                                : <></>
                            }
                            <Form.Item>
                                {isDeleted ?
                                    <Button shape="circle" style={{ borderColor: "darkorange" }} onClick={() =>
                                        restoreTache(id)
                                            .then(() => {
                                                setLocalTache(tacheStore.tache);
                                                setIsDeleted(false);
                                            })}
                                    >
                                        <UndoOutlined style={{ color: 'darkorange' }} />
                                    </Button>
                                    :
                                    <TimerButton timer={10} whileWaiting={setToDelete} onClick={() =>
                                        deleteTache(id)
                                        .then(() => {
                                            listAllTaches(props.afficherSupprimes) // faire passer le bool afficheSupprime
                                            .then(() => {
                                                props.functionMaj(tacheStore.liensTaches!);
                                                setToDelete(false);
                                            })
                                        })}
                                    />
                                }
                            </Form.Item>
                            </Space>
                        </Flex>
                    }
                >
                    {changeTache ?
                        <>
                            <Form.Item>
                                <TextArea showCount disabled={isDeleted || toDelete} maxLength={200} rows={4} onChange={handleDescriptionChange} value={description} />
                            </Form.Item>
                            <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'right' }}>
                                <Form.Item>
                                    <Button value="Annuler" disabled={isDeleted || toDelete} onClick={() => { setDescription(localTache?.description); setChangeTache(false) }}>Annuler</Button>
                                </Form.Item>
                                <Form.Item>
                                    <Button value="Enregistrer" disabled={isDeleted || toDelete} onClick={validerDescriptionChange}>Valider</Button>
                                </Form.Item>
                            </Space>
                        </>
                        :
                        <p onDoubleClick={() => isDeleted || toDelete ? null : setChangeTache(true)} style={{ color: localTache?.statut == 'Brouillon' ? 'gray' : 'black', fontStyle: localTache?.statut == 'Brouillon' ? 'italic' : 'normal' }}>{description}</p>
                    }
                </Card>
            </Form>
        </>
    );
});
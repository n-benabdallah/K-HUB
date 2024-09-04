/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, DeleteOutlined, DownOutlined } from '@ant-design/icons';
import { Button, Dropdown, Form, Input, message, Radio, Space } from 'antd';
import { observer } from 'mobx-react-lite';
import { SetStateAction, useState } from 'react';
import { CreerTacheCommand } from '../../app/models/taches/Tache';
import { useStore } from '../../app/stores/Store';
import { LienTache } from '../../app/models/taches/LienTache';

const { TextArea } = Input;

interface IMyProps { functionMaj: (liens: LienTache[]) => void, categorieColors, categorieItems, criticiteItems, typeItems }
export default observer(function TacheCreate(props: IMyProps) {

    const { tacheStore } = useStore();
    const { createTache, listAllTaches } = tacheStore;

    const [statut, setStatut] = useState("brouillon");
    const [categorie, setCategorie] = useState("production");
    const [type, setType] = useState("etude");
    const [criticite, setCriticite] = useState("normal");
    const [description, setDescription] = useState("");
    const [titre, setTitre] = useState("");
    //const [coucheMetier, setCoucheMetier] = useState("Dossier"); // TODO : Passer par useParams? ou par les propriétés? ou par tacheStore? 
    //const [coucheMetierId, setCoucheMetierId] = useState("");
    //const [module, setModule] = useState("ModuleTaches");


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
    }

    const handleDescriptionChange = (event: React.ChangeEvent<HTMLTextAreaElement>) => {
        setDescription(event.currentTarget.value);
    }

    const creerTache = () => {
        const command = new CreerTacheCommand();
        command.statut = statut;
        command.categorie = categorie;
        command.criticite = criticite;
        command.type = type;
        command.description = description;
        command.titre = titre;
        command.personneAffecteeId = undefined;
        command.coucheMetier = "Dossier";
        command.coucheMetierId = "17390F27-0707-4F04-808D-08DC91D72B4E";
        command.createurID = "3fa85f64-5717-4562-b3fc-2c963f66afa6";
        command.module = "ModuleTaches";

        createTache(command)
            .then(() => {
                listAllTaches(false)
                    .then(() => {
                        props.functionMaj(tacheStore.liensTaches!);
                    });

                resetFormulaire();
            });
    }

    const resetFormulaire = () => {
        setStatut("brouillon");
        setCategorie("production");
        setType("etude");
        setCriticite("normal");
        setDescription("");
        setTitre("");
    }

    return (
        <>
            <Form
                name="layout-multiple-horizontal"
                layout="horizontal"
                style={{
                    maxWidth: 600,
                    border: "1px solid lightGray",
                    borderRadius: "10px",
                    padding: "10px",
                    margin: "10px"
                }}
                labelCol={{
                    span: 4,
                }}
                wrapperCol={{
                    span: 24,
                }}
            >
                <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'right' }}>
                    <Form.Item>
                        <Radio.Group
                            value={statut}
                            onChange={(e) => setStatut(e.target.value)}
                        >
                            <Radio.Button value="brouillon">B</Radio.Button>
                            <Radio.Button value="publie">P</Radio.Button>
                        </Radio.Group>
                    </Form.Item>
                    <Form.Item>
                        <Button type={statut == "brouillon" ? "dashed" : "default"} shape="circle" style={{ borderColor: statut == "brouillon" ? "lightgreen" : "green" }} onClick={creerTache}>
                            <CheckOutlined style={{ color: statut == "brouillon" ? "lightgreen" : "green" }} />
                        </Button>
                    </Form.Item>
                    <Form.Item>
                        <Button danger shape="circle" onClick={resetFormulaire}>
                            <Space>
                                <DeleteOutlined />
                            </Space>
                        </Button>
                    </Form.Item>
                </Space>
                <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'right' }}>
                    <Form.Item>
                        <Dropdown menu={criticiteMenuProps}>
                            <Button value={criticite}>
                                <Space>
                                    {criticite.substr(0,3)}
                                    <DownOutlined />
                                </Space>
                            </Button>
                        </Dropdown>
                    </Form.Item>
                    <Form.Item>
                        <Dropdown menu={categorieMenuProps}>
                            <Button value={categorie}>
                                <Space>
                                    {categorie.substr(0, 3)}
                                    <DownOutlined />
                                </Space>
                            </Button>
                        </Dropdown>
                    </Form.Item>
                    <Form.Item>
                        <Dropdown menu={typeMenuProps}>
                            <Button value={type}>
                                <Space>
                                    {type.substr(0, 3)}
                                    <DownOutlined />
                                </Space>
                            </Button>
                        </Dropdown>
                    </Form.Item>
                </Space>
                <Form.Item>
                    <Input placeholder="Titre" maxLength={100} onChange={handleTitreChange} value={titre} />
                </Form.Item>
                <Form.Item>
                    <TextArea placeholder="Description" showCount maxLength={200} rows={2} onChange={handleDescriptionChange} value={description} />
                </Form.Item>
            </Form>
        </>
    );
});
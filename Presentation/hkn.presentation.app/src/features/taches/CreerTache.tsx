/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, DeleteOutlined } from '@ant-design/icons';
import { Button, Form, Input, message, Radio, Space } from 'antd';
import { observer } from 'mobx-react-lite';
import { SetStateAction, useState } from 'react';
import { LienTache } from '../../app/models/taches/LienTache';
import { CreerTacheCommand } from '../../app/models/taches/Tache';
import { categorieItems } from '../../app/models/taches/TacheCategorie';
import { criticiteItems } from '../../app/models/taches/TacheCriticite';
import { typeItems } from '../../app/models/taches/TacheType';
import { useStore } from '../../app/stores/Store';
import DropdownSelect from '../composants/DropdownSelect';

const { TextArea } = Input;

interface IMyProps { majRender: (liens: LienTache[]) => void, afficherSupprimes, coucheMetier, coucheMetierId }
export default observer(function TacheCreate(props: IMyProps) {

    const { tacheStore } = useStore();
    const { creerTacheFeature, filtrerTachesFeature } = tacheStore;

    const [statut, setStatut] = useState("brouillon");
    const [categorie, setCategorie] = useState("production");
    const [type, setType] = useState("etude");
    const [criticite, setCriticite] = useState("normal");
    const [description, setDescription] = useState("");
    const [titre, setTitre] = useState("");
    const [coucheMetier, setCoucheMetier] = useState(props.coucheMetier); 
    const [coucheMetierId, setCoucheMetierId] = useState(props.coucheMetierId);
    const [module, setModule] = useState("ModuleTaches");


    const handleTypeMenuClick = (e: { key: SetStateAction<string>; }) => {
        setType(e);
        message.info('Vous avez selectionne le type ' + e);
    };

    const handleCategorieMenuClick = (e: { key: SetStateAction<string>; }) => {
        setCategorie(e);
        message.info('Vous avez selectionne la categorie ' + e);
    };

    const handleCriticiteMenuClick = (e: { key: SetStateAction<string>; }) => {
        setCriticite(e);
        message.info('Vous avez selectionne le niveau de criticite ' + e);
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
        command.coucheMetier = coucheMetier;
        command.coucheMetierId = coucheMetierId;
        command.module = module;
        command.createurID = "3fa85f64-5717-4562-b3fc-2c963f66afa6";

        creerTacheFeature(command)
        .then(() => {
            filtrerTachesFeature("coucheMetierId=" + props.coucheMetierId + "&coucheMetier=" + props.coucheMetier + "&InclureSupprime=" + props.afficherSupprimes)
            .then(() => {
                props.majRender(tacheStore.liensTaches!);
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
                    maxWidth: 800,
                    border: "1px solid lightGray",
                    borderRadius: "10px",
                    padding: "10px",
                    marginBottom: "10px"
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
                            <Radio.Button value="brouillon">Brouillon</Radio.Button>
                            <Radio.Button value="publie">Publier</Radio.Button>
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
                        <DropdownSelect element={criticite} value={criticite} items={criticiteItems} onclick={handleCriticiteMenuClick} allowclear={false} />
                    </Form.Item>
                    <Form.Item>
                        <DropdownSelect element={categorie} value={categorie} items={categorieItems} onclick={handleCategorieMenuClick} allowclear={false} />
                    </Form.Item>
                    <Form.Item>
                        <DropdownSelect element={type} value={type} items={typeItems} onclick={handleTypeMenuClick} allowclear={false} />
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
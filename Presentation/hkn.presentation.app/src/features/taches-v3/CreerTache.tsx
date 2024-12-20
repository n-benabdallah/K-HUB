/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, CloseOutlined, DeleteOutlined } from '@ant-design/icons';
import { Button, Drawer, Form, Input, message, Radio, Space } from 'antd';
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

interface IMyProps { majRender: (liens: LienTache[]) => void, afficherSupprimes, coucheMetier, coucheMetierId, creationTache, setCreationTache }
export default observer(function CreerTache(props: IMyProps) {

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

    const handleCancel = () => {
        props.setCreationTache(false);
        resetFormulaire();
    };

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

            handleCancel();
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
            <Drawer
                title={props.creationTache ? "Creer tache" : undefined}
                placement="right"
                onClose={handleCancel}
                open={props.creationTache}
                closable={false}
                extra={
                    <Space>
                        <Button shape="circle" style={{ borderColor: "gray" }} onClick={handleCancel}>
                            <CloseOutlined style={{ color: "gray" }} />
                        </Button>
                        <Button type={statut == "brouillon" ? "dashed" : "default"} shape="circle" style={{ borderColor: statut == "brouillon" ? "lightgreen" : "green" }} onClick={creerTache}>
                            <CheckOutlined style={{ color: statut == "brouillon" ? "lightgreen" : "green" }} />
                        </Button>
                    </Space>
                }
            >
            <Form>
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
                        <DropdownSelect element={criticite} value={criticite} items={criticiteItems} onclick={handleCriticiteMenuClick} />
                    </Form.Item>
                    <Form.Item>
                        <DropdownSelect element={categorie} value={categorie} items={categorieItems} onclick={handleCategorieMenuClick} />
                    </Form.Item>
                    <Form.Item>
                        <DropdownSelect element={type} value={type} items={typeItems} onclick={handleTypeMenuClick} />
                    </Form.Item>
                    <Form.Item>
                        <Input placeholder="Titre" maxLength={100} onChange={handleTitreChange} value={titre} />
                    </Form.Item>
                    <Form.Item>
                        <TextArea placeholder="Description" showCount maxLength={200} rows={2} onChange={handleDescriptionChange} value={description} />
                    </Form.Item>
                </Form>
            </Drawer>
        </>
    );
});
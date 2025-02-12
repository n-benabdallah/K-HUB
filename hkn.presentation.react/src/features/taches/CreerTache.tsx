/* eslint-disable react-refresh/only-export-components */
import { Drawer, Flex, Form, Input, message, Radio } from 'antd';
import { observer } from 'mobx-react-lite';
import { useState } from 'react';
import { LienTache } from '../../app/models/taches/LienTache';
import { CreerTacheCommand } from '../../app/models/taches/Tache';
import { categorieItems } from '../../app/models/taches/TacheCategorieEnum';
import { criticiteItems } from '../../app/models/taches/TacheCriticiteEnum';
import { typeItems } from '../../app/models/taches/TacheTypeEnum';
import { useStore } from '../../app/stores/Store';
import BoutonAction from '../composants/BoutonAction';
import DropdownSelect from '../composants/DropdownSelect';
import BoutonNeutre from '../composants/BoutonNeutre';
import ReturnDiv from '../composants/ReturnDiv';
import { BoutonShape, BoutonSize } from '../composants/BoutonEnum';

const { TextArea } = Input;

interface IMyProps {
    setLiensTaches: (arg0: LienTache[] | undefined) => void,
    coucheMetierId: string,
    coucheMetier: string,
    creationTache: boolean , setCreationTache: (arg0: boolean) => void
    afficherSupprimes: boolean,
}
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


    const handleTypeMenuClick = (e: string) => {
        setType(e);
        message.info('Vous avez selectionne le type ' + e);
    };

    const handleCategorieMenuClick = (e: string) => {
        setCategorie(e);
        message.info('Vous avez selectionne la categorie ' + e);
    };

    const handleCriticiteMenuClick = (e: string) => {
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
                        props.setLiensTaches(tacheStore.liensTaches);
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

    const handleCancel = () => {
        props.setCreationTache(false);
        resetFormulaire();
    };

    return (
        <ReturnDiv
            content={
                <Drawer
                    title={props.creationTache ? "Creer tache" : undefined}
                    placement="right"
                    width={"35%"}
                    onClose={handleCancel}
                    open={props.creationTache}
                    closable={false}
                    footer={
                        <Flex justify="space-between">
                            <BoutonNeutre shape={BoutonShape.default} size={BoutonSize.large} content="Annuler" onClick={handleCancel} />
                            <BoutonAction shape={BoutonShape.default} size={BoutonSize.large} content="Valider" onClick={creerTache} />
                        </Flex>
                    }
                >
                    <Form>
                        <Form.Item>
                            <Radio.Group value={statut} onChange={(e) => setStatut(e.target.value)}>
                                <Radio.Button value="brouillon">Brouillon</Radio.Button>
                                <Radio.Button value="publie">Publier</Radio.Button>
                            </Radio.Group>
                        </Form.Item>
                        <Form.Item>
                            <DropdownSelect
                                element={criticite}
                                value={criticite}
                                items={criticiteItems}
                                onclick={handleCriticiteMenuClick}
                            />
                        </Form.Item>
                        <Form.Item>
                            <DropdownSelect
                                element={categorie}
                                value={categorie}
                                items={categorieItems}
                                onclick={handleCategorieMenuClick}
                            />
                        </Form.Item>
                        <Form.Item>
                            <DropdownSelect
                                element={type}
                                value={type}
                                items={typeItems}
                                onclick={handleTypeMenuClick}
                            />
                        </Form.Item>
                        <Form.Item>
                            <Input placeholder="Titre" maxLength={100} onChange={handleTitreChange} value={titre} />
                        </Form.Item>
                        <Form.Item>
                            <TextArea placeholder="Description" showCount maxLength={200} rows={2} onChange={handleDescriptionChange} value={description} />
                        </Form.Item>
                    </Form>
                </Drawer>
            }
        />
    );
});
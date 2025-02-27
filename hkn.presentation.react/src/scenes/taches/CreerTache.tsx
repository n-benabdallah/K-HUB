/* eslint-disable react-refresh/only-export-components */
import { Drawer, Flex, Form, Input, message, Radio } from 'antd';
import { observer } from 'mobx-react-lite';
import { useState } from 'react';
import BoutonAction from '../../composants/commun/BoutonAction';
import { BoutonShapeEnum, BoutonSizeEnum } from '../../composants/commun/BoutonEnum';
import BoutonNeutre from '../../composants/commun/BoutonNeutre';
import DropdownSelect from '../../composants/commun/DropdownSelect';
import ReturnDiv from '../../composants/commun/ReturnDiv';
import { LienTache, FiltrerLienTacheCommand } from '../../services/models/taches/LienTache';
import { LienTacheCoucheMetierEnum } from '../../services/models/taches/LienTacheCoucheMetierEnum';
import { LienTacheModuleEnum } from '../../services/models/taches/LienTacheModuleEnum';
import { CreerTacheCommand } from '../../services/models/taches/Tache';
import { TacheCategorieEnum, categorieItems } from '../../services/models/taches/TacheCategorieEnum';
import { TacheCriticiteEnum, criticiteItems } from '../../services/models/taches/TacheCriticiteEnum';
import { TacheStatutEnum } from '../../services/models/taches/TacheStatutEnum';
import { TacheTypeEnum, typeItems } from '../../services/models/taches/TacheTypeEnum';
import { useStore } from '../../services/stores/Store';

const { TextArea } = Input;

interface IMyProps {
    setLiensTaches: (arg0: LienTache[] | undefined) => void,
    coucheMetierId: string,
    coucheMetier: string | LienTacheCoucheMetierEnum,
    creationTache: boolean , setCreationTache: (arg0: boolean) => void
    afficherSupprimes: boolean,
}
export default observer(function CreerTache(props: IMyProps) {

    const { tacheStore } = useStore();
    const { creerTacheFeature, filtrerLiensTachesFeature } = tacheStore;

    const [statut, setStatut] = useState(TacheStatutEnum.Brouillon);
    const [categorie, setCategorie] = useState(TacheCategorieEnum.Production);
    const [type, setType] = useState(TacheTypeEnum.Etude);
    const [criticite, setCriticite] = useState(TacheCriticiteEnum.Normal);
    const [description, setDescription] = useState("");
    const [titre, setTitre] = useState("");
    const [coucheMetier, setCoucheMetier] = useState(props.coucheMetier); 
    const [coucheMetierId, setCoucheMetierId] = useState(props.coucheMetierId);
    const [module, setModule] = useState(LienTacheModuleEnum.ModuleTaches);


    const handleTypeMenuClick = (e: TacheTypeEnum) => {
        setType(e);
        message.info('Vous avez selectionne le type ' + e);
    };

    const handleCategorieMenuClick = (e: TacheCategorieEnum) => {
        setCategorie(e);
        message.info('Vous avez selectionne la categorie ' + e);
    };

    const handleCriticiteMenuClick = (e: TacheCriticiteEnum) => {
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
                const tacheFiltre = new FiltrerLienTacheCommand();
                tacheFiltre.coucheMetierId = props.coucheMetierId;
                tacheFiltre.coucheMetier = props.coucheMetier;
                tacheFiltre.inclureSupprime = props.afficherSupprimes;
                filtrerLiensTachesFeature(tacheFiltre)
                    .then(() => {
                        props.setLiensTaches(tacheStore.liensTaches);
                    });

                handleCancel();
            });
    }

    const resetFormulaire = () => {
        setStatut(TacheStatutEnum.Brouillon);
        setCategorie(TacheCategorieEnum.Production);
        setType(TacheTypeEnum.Etude);
        setCriticite(TacheCriticiteEnum.Normal);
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
                            <BoutonNeutre shape={BoutonShapeEnum.default} size={BoutonSizeEnum.large} content="Annuler" onClick={handleCancel} />
                            <BoutonAction shape={BoutonShapeEnum.default} size={BoutonSizeEnum.large} content="Valider" onClick={creerTache} />
                        </Flex>
                    }
                >
                    <Form>
                        <Form.Item>
                            <Radio.Group value={statut} onChange={(e) => setStatut(e.target.value)}>
                                <Radio.Button value={TacheStatutEnum.Brouillon}>Brouillon</Radio.Button>
                                <Radio.Button value={TacheStatutEnum.Publie}>Publier</Radio.Button>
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
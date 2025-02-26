/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, CloseOutlined } from '@ant-design/icons';
import { Flex, Space, Switch } from 'antd';
import Search from 'antd/es/input/Search';
import { observer } from "mobx-react-lite";
import { useState } from 'react';
import DropdownSelect from '../../commun/DropdownSelect';
import ReturnDiv from '../../commun/ReturnDiv';
import { LienTache, FiltrerLienTacheCommand } from '../../../services/models/taches/LienTache';
import { LienTacheCoucheMetierEnum } from '../../../services/models/taches/LienTacheCoucheMetierEnum';
import { LienTacheModuleEnum } from '../../../services/models/taches/LienTacheModuleEnum';
import { categorieItems } from '../../../services/models/taches/TacheCategorieEnum';
import { criticiteItems } from '../../../services/models/taches/TacheCriticiteEnum';
import { statutItems } from '../../../services/models/taches/TacheStatutEnum';
import { typeItems } from '../../../services/models/taches/TacheTypeEnum';
import { useStore } from '../../../services/stores/Store';

interface IMyProps {
    setLiensTaches: (arg0: LienTache[] | undefined) => void,
    coucheMetierId: string,
    coucheMetier: string | LienTacheCoucheMetierEnum,
    setAfficherSupprimes: (arg0: boolean) => void
}

export default observer(function App(props: IMyProps) {

    const { tacheStore } = useStore();
    const { filtrerLiensTachesFeature } = tacheStore;

    const [criticite, setCriticite] = useState("");
    const [statut, setStatut] = useState("");
    const [categorie, setCategorie] = useState("");
    const [type, setType] = useState("");
    const [titre, setTitre] = useState("");
    const [coucheMetier, setCoucheMetier] = useState(props.coucheMetier);
    const [coucheMetierId, setCoucheMetierId] = useState(props.coucheMetierId);
    const [module, setModule] = useState(LienTacheModuleEnum.ModuleTaches);
    const [inclureSupprime, setInclureSupprime] = useState(false);

    function handleStatutChange(event: string) {
        setStatut(event);

        const tacheFiltre = new FiltrerLienTacheCommand();
        tacheFiltre.coucheMetierId = coucheMetierId;
        tacheFiltre.coucheMetier = coucheMetier;
        tacheFiltre.statut = event;
        tacheFiltre.criticite = criticite;
        tacheFiltre.type = type;
        tacheFiltre.categorie = categorie;
        tacheFiltre.titre = titre;
        tacheFiltre.inclureSupprime = inclureSupprime;
        filtrerLiensTachesFeature(tacheFiltre)
            .then(() => {
                console.log(tacheStore.liensTaches);
                props.setLiensTaches(tacheStore.liensTaches);
            });
    }

    function handleTypeChange(event: string) {
        setType(event);

        const tacheFiltre = new FiltrerLienTacheCommand();
        tacheFiltre.coucheMetierId = coucheMetierId;
        tacheFiltre.coucheMetier = coucheMetier;
        tacheFiltre.statut = statut;
        tacheFiltre.criticite = criticite;
        tacheFiltre.type = event;
        tacheFiltre.categorie = categorie;
        tacheFiltre.titre = titre;
        tacheFiltre.inclureSupprime = inclureSupprime;
        filtrerLiensTachesFeature(tacheFiltre)
            .then(() => {
                console.log(tacheStore.liensTaches);
                props.setLiensTaches(tacheStore.liensTaches);
            });
    }

    function handleCategorieChange(event: string) {
        setCategorie(event);

        const tacheFiltre = new FiltrerLienTacheCommand();
        tacheFiltre.coucheMetierId = coucheMetierId;
        tacheFiltre.coucheMetier = coucheMetier;
        tacheFiltre.statut = statut;
        tacheFiltre.criticite = criticite;
        tacheFiltre.type = type;
        tacheFiltre.categorie = event;
        tacheFiltre.titre = titre;
        tacheFiltre.inclureSupprime = inclureSupprime;
        filtrerLiensTachesFeature(tacheFiltre)
            .then(() => {
                console.log(tacheStore.liensTaches);
                props.setLiensTaches(tacheStore.liensTaches);
            });
    }

    function handleCriticiteChange(event: string) {
        setCriticite(event);

        const tacheFiltre = new FiltrerLienTacheCommand();
        tacheFiltre.coucheMetierId = coucheMetierId;
        tacheFiltre.coucheMetier = coucheMetier;
        tacheFiltre.statut = statut;
        tacheFiltre.criticite = event;
        tacheFiltre.type = type;
        tacheFiltre.categorie = categorie;
        tacheFiltre.titre = titre;
        tacheFiltre.inclureSupprime = inclureSupprime;
        filtrerLiensTachesFeature(tacheFiltre)
            .then(() => {
                console.log(tacheStore.liensTaches);
                props.setLiensTaches(tacheStore.liensTaches);
            });
    }

    function handleTitreChange(event: React.ChangeEvent<HTMLInputElement>) {
        setTitre(event.currentTarget.value);
    }

    function handleSearch(event: string) {
        const tacheFiltre = new FiltrerLienTacheCommand();
        tacheFiltre.coucheMetierId = coucheMetierId;
        tacheFiltre.coucheMetier = coucheMetier;
        tacheFiltre.statut = statut;
        tacheFiltre.criticite = criticite;
        tacheFiltre.type = type;
        tacheFiltre.categorie = categorie;
        tacheFiltre.titre = event;
        tacheFiltre.inclureSupprime = inclureSupprime;
        filtrerLiensTachesFeature(tacheFiltre)
            .then(() => {
                console.log(tacheStore.liensTaches);
                props.setLiensTaches(tacheStore.liensTaches);
            });
    }

    async function handleInclureSupprimeChange(event: boolean) {
        setInclureSupprime(event);
        props.setAfficherSupprimes(event);

        const tacheFiltre = new FiltrerLienTacheCommand();
        tacheFiltre.coucheMetierId = coucheMetierId;
        tacheFiltre.coucheMetier = coucheMetier;
        tacheFiltre.statut = statut;
        tacheFiltre.criticite = criticite;
        tacheFiltre.type = type;
        tacheFiltre.categorie = categorie;
        tacheFiltre.titre = titre;
        tacheFiltre.inclureSupprime = event;
        filtrerLiensTachesFeature(tacheFiltre)
            .then(() => {
                console.log(tacheStore.liensTaches);
                props.setLiensTaches(tacheStore.liensTaches);
            });
    }

    //function handleCoucheMetierChange(event: React.ChangeEvent<HTMLSelectElement>) {
    //    setCoucheMetier(event.currentTarget.value);
    //}
    //function handleCoucheMetierIdChange(event: React.ChangeEvent<HTMLInputElement>) {
    //    setCoucheMetierId(event.currentTarget.value);
    //}
    //function handleModuleChange(event: React.ChangeEvent<HTMLInputElement>) {
    //    setModule(event.currentTarget.value);
    //}

    return (
        <ReturnDiv
            content={
                <Flex
                    align="center"
                    justify="space-between"
                    style={{ maxWidth: "80%" }}>
                    <Space direction="vertical">
                        <label>Criticite : </label>
                        <DropdownSelect element={criticite} value={criticite} items={criticiteItems} onclick={handleCriticiteChange} allowclear={true} />
                    </Space>
                    <Space direction="vertical">
                        <label>Categorie : </label>
                        <DropdownSelect element={categorie} value={categorie} items={categorieItems} onclick={handleCategorieChange} allowclear={true} />
                    </Space>
                    <Space direction="vertical">
                        <label>Type : </label>
                        <DropdownSelect element={type} value={type} items={typeItems} onclick={handleTypeChange} allowclear={true} />
                    </Space>
                    <Space direction="vertical">
                        <label>Statut : </label>
                        <DropdownSelect element={statut} value={statut} items={statutItems} onclick={handleStatutChange} allowclear={true} />
                    </Space>
                    <Space direction="vertical">
                        <label>Mot-cle : </label>
                        <Search
                            placeholder=""
                            allowClear
                            onChange={handleTitreChange}
                            onSearch={handleSearch}
                            style={{ width: "120%" }}
                        />
                    </Space>
                    <Space direction="vertical">
                        <label><br /></label>
                        <Switch
                            checkedChildren={<CheckOutlined />}
                            unCheckedChildren={<CloseOutlined />}
                            defaultChecked={false}
                            onChange={e => handleInclureSupprimeChange(e)}
                            title="Afficher les taches supprimees"
                        />
                    </Space>
                </Flex>
            }
        />
    );
});
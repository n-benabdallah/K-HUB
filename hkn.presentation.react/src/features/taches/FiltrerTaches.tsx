/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, CloseOutlined } from '@ant-design/icons';
import { Flex, Space, Switch, Tag } from 'antd';
import Search from 'antd/es/input/Search';
import { observer } from "mobx-react-lite";
import { useState } from 'react';
import { LienTache } from '../../app/models/taches/LienTache';
import { categorieItems } from '../../app/models/taches/TacheCategorieEnum';
import { criticiteItems } from '../../app/models/taches/TacheCriticiteEnum';
import { statutItems } from '../../app/models/taches/TacheStatutEnum';
import { typeItems } from '../../app/models/taches/TacheTypeEnum';
import { useStore } from '../../app/stores/Store';
import DropdownSelect from '../composants/DropdownSelect';
import ReturnDiv from '../composants/ReturnDiv';
import { LienTacheCoucheMetierEnum } from '../../app/models/taches/LienTacheCoucheMetierEnum';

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
    const [module, setModule] = useState("ModuleTaches");
    const [inclureSupprime, setInclureSupprime] = useState(false);

    function handleStatutChange(event: string) {
        setStatut(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, event, criticite, type, categorie, titre, inclureSupprime.toString());
        filtrerLiensTachesFeature(filtre)
            .then(() => {
                console.log(filtre);
                console.log(tacheStore.liensTaches);
                props.setLiensTaches(tacheStore.liensTaches);
            });
    }
    function handleTypeChange(event: string) {
        setType(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, criticite, event, categorie, titre, inclureSupprime.toString());
        filtrerLiensTachesFeature(filtre)
            .then(() => {
                console.log(filtre);
                console.log(tacheStore.liensTaches);
                props.setLiensTaches(tacheStore.liensTaches);
            });
    }
    function handleCategorieChange(event: string) {
        setCategorie(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, criticite, type, event, titre, inclureSupprime.toString());
        filtrerLiensTachesFeature(filtre)
            .then(() => {
                console.log(filtre);
                console.log(tacheStore.liensTaches);
                props.setLiensTaches(tacheStore.liensTaches);
            });
    }
    function handleCriticiteChange(event: string) {
        setCriticite(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, event, type, categorie, titre, inclureSupprime.toString());
        filtrerLiensTachesFeature(filtre)
            .then(() => {
                console.log(filtre);
                console.log(tacheStore.liensTaches);
                props.setLiensTaches(tacheStore.liensTaches);
            });
    }
    function handleTitreChange(event: React.ChangeEvent<HTMLInputElement>) {
        setTitre(event.currentTarget.value);
    }
    function handleSearch(event: string) {
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, criticite, type, categorie, event, inclureSupprime.toString());
        filtrerLiensTachesFeature(filtre)
            .then(() => {
                console.log(filtre);
                console.log(tacheStore.liensTaches);
                props.setLiensTaches(tacheStore.liensTaches);
            });
    }
    async function handleInclureSupprimeChange(event: boolean) {
        setInclureSupprime(event);
        props.setAfficherSupprimes(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, criticite, type, categorie, titre, event.toString());
        filtrerLiensTachesFeature(filtre)
            .then(() => {
                console.log(filtre);
                console.log(tacheStore.liensTaches);
                props.setLiensTaches(tacheStore.liensTaches);
            });
    }

    const resetFiltre = function (localCoucheMetierId: string, localCoucheMetier: string, localStatut: string, localCriticite: string, localType: string, localCategorie: string, localTitre: string, localInclureSupprime: string): string {
        let filtre = "";
        if (localCoucheMetierId != '' && localCoucheMetierId != undefined) {
            filtre = filtre + `coucheMetierId=${localCoucheMetierId}&`;
        }

        if (localCoucheMetier != '' && localCoucheMetier != undefined) {
            filtre = filtre + `coucheMetier=${localCoucheMetier}&`;
        }

        if (localStatut != '' && localStatut != undefined) {
            filtre = filtre + `Statut=${localStatut}&`;
        }

        if (localCriticite != '' && localCriticite != undefined) {
            filtre = filtre + `Criticite=${localCriticite}&`;
        }

        if (localCategorie != '' && localCategorie != undefined) {
            filtre = filtre + `Categorie=${localCategorie}&`;
        }

        if (localType != '' && localType != undefined) {
            filtre = filtre + `Type=${localType}&`;
        }

        if (localTitre != '' && localTitre != undefined) {
            filtre = filtre + `Titre=${localTitre}&`;
        }

        filtre = filtre + `InclureSupprime=${localInclureSupprime}`;
        return filtre;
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
                            onChange={(e) => {
                                handleInclureSupprimeChange(e);
                            }}
                            title="Afficher les taches supprimees"
                        />
                    </Space>
                </Flex>
            }
        />
    );
});
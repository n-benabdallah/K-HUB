/* eslint-disable react-refresh/only-export-components */
import { observer } from "mobx-react-lite";
import { CheckOutlined, CloseOutlined, EyeOutlined, WarningOutlined } from '@ant-design/icons';
import { Flex, Select, Space, Switch } from 'antd';
import Search from 'antd/es/input/Search';
import { LienTache } from '../../app/models/taches/LienTache';
import { Label } from 'semantic-ui-react';
import { useStore } from '../../app/stores/Store';
import { useState } from 'react';

interface IMyProps { functionMaj: (liens: LienTache[]) => void, setAfficherSupprimes, categorieColors, categorieItems, criticiteItems, typeItems }

export default observer(function App(props: IMyProps) {

    const { tacheStore } = useStore();
    const { filterTaches } = tacheStore;

    const [criticite, setCriticite] = useState("");
    const [statut, setStatut] = useState("");
    const [categorie, setCategorie] = useState("");
    const [type, setType] = useState("");
    const [titre, setTitre] = useState("");
    const [coucheMetier, setCoucheMetier] = useState("Dossier");
    const [coucheMetierId, setCoucheMetierId] = useState("17390F27-0707-4F04-808D-08DC91D72B4E");
    const [module, setModule] = useState("ModuleTaches");
    const [inclureSupprime, setInclureSupprime] = useState(false);

    function handleStatutChange(event: string) {
        setStatut(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, event, criticite, type, categorie, titre, inclureSupprime.toString());
        filterTaches(filtre)
            .then(() => {
                console.log(filtre);
                console.log(tacheStore.liensTaches);
                props.functionMaj(tacheStore.liensTaches!);
            });
    }
    function handleTypeChange(event: string) {
        setType(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, criticite, event, categorie, titre, inclureSupprime.toString());
        filterTaches(filtre)
            .then(() => {
                console.log(filtre);
                console.log(tacheStore.liensTaches);
                props.functionMaj(tacheStore.liensTaches!);
            });
    }
    function handleCategorieChange(event: string) {
        setCategorie(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, criticite, type, event, titre, inclureSupprime.toString());
        filterTaches(filtre)
            .then(() => {
                console.log(filtre);
                console.log(tacheStore.liensTaches);
                props.functionMaj(tacheStore.liensTaches!);
            });
    }
    function handleCriticiteChange(event: string) {
        setCriticite(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, event, type, categorie, titre, inclureSupprime.toString());
        filterTaches(filtre)
            .then(() => {
                console.log(filtre);
                console.log(tacheStore.liensTaches);
                props.functionMaj(tacheStore.liensTaches!);
            });
    }
    function handleTitreChange(event: React.ChangeEvent<HTMLInputElement>) {
        setTitre(event.currentTarget.value);
    }
    function handleSearch(event: string) {
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, criticite, type, categorie, event, inclureSupprime.toString());
        filterTaches(filtre)
            .then(() => {
                console.log(filtre);
                console.log(tacheStore.liensTaches);
                props.functionMaj(tacheStore.liensTaches!);
            });
    }
    async function handleInclureSupprimeChange(event: boolean) {
        setInclureSupprime(event);
        props.setAfficherSupprimes(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, criticite, type, categorie, titre, event.toString());
        filterTaches(filtre)
            .then(() => {
                console.log(filtre);
                console.log(tacheStore.liensTaches);
                props.functionMaj(tacheStore.liensTaches!);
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
        <Flex vertical>
            <Flex
                align="center"
                justify="space-between"
                style={{ maxWidth: 800 }}>
                <Space direction="vertical">
                    <Label>Criticite : </Label>
                    <Select
                        title="Criticite"
                        onChange={handleCriticiteChange}
                        style={{
                            width: 100,
                        }}
                        allowClear
                        options={props.criticiteItems}
                    />
                </Space>
                <Space direction="vertical">
                    <Label>Categorie : </Label>
                    <Select
                        title="Categorie"
                        onChange={handleCategorieChange}
                        style={{
                            width: 100,
                        }}
                        allowClear
                        options={props.categorieItems}
                    />
                </Space>
                <Space direction="vertical">
                    <Label>Type : </Label>
                    <Select
                        title="Type"
                        onChange={handleTypeChange}
                        style={{
                            width: 100,
                        }}
                        allowClear
                        options={props.typeItems}
                    />
                </Space>
                <Space direction="vertical">
                    <Label>Statut : </Label>
                    <Select
                        title="Statut"
                        value={statut}
                        onChange={handleStatutChange}
                        style={{
                            width: 100,
                        }}
                        allowClear
                        options={[
                            {
                                value: 'brouillon',
                                label: (
                                    <>
                                        <CheckOutlined style={{ color: "lightgreen" }} />{" "}Brouillon
                                    </>
                                )
                            },
                            {
                                value: 'publie',
                                label: (
                                    <>
                                        <CheckOutlined style={{ color: "green" }} />{" "}Publie
                                    </>
                                )
                            },
                        ]}
                    />
                </Space>
                <Space direction="vertical">
                    <Label>Mot-cle : </Label>
                    <Search
                        placeholder=""
                        allowClear
                        onChange={handleTitreChange}
                        onSearch={handleSearch}
                        style={{ width: 300 }}
                    />
                </Space>
                <Space direction="vertical">
                    <Label><br /></Label>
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
        </Flex>
    );
});
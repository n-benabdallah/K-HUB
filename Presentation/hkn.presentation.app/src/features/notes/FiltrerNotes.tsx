/* eslint-disable react-refresh/only-export-components */
import { observer } from "mobx-react-lite";
import { CheckOutlined, CloseOutlined, EyeOutlined, WarningOutlined } from '@ant-design/icons';
import { Flex, Select, Space, Switch } from 'antd';
import Search from 'antd/es/input/Search';
import { LienNote } from '../../app/models/notes/LienNote';
import { Label } from 'semantic-ui-react';
import { useStore } from '../../app/stores/Store';
import { useState } from 'react';

interface IMyProps { functionMaj: (liens: LienNote[]) => void, }

export default observer(function App(props: IMyProps) {

    const { noteStore } = useStore();
    const { filterNotes } = noteStore;

    const [visibilite, setVisibilite] = useState("");
    const [criticite, setCriticite] = useState("");
    const [statut, setStatut] = useState("");
    const [commentaire, setCommentaire] = useState("");
    const [coucheMetier, setCoucheMetier] = useState("Dossier");
    const [coucheMetierId, setCoucheMetierId] = useState("17390F27-0707-4F04-808D-08DC91D72B4E");
    const [module, setModule] = useState("ModuleNotes");
    const [inclureSupprime, setInclureSupprime] = useState(false);

    function handleStatutChange(event: string) {
        setStatut(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, event, criticite, visibilite, commentaire, inclureSupprime.toString());
        filterNotes(filtre)
            .then(() => {
                console.log(filtre);
                console.log(noteStore.liensNotes);
                props.functionMaj(noteStore.liensNotes!);
            });
    }
    function handleVisibiliteChange(event: string) {
        setVisibilite(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, criticite, event, commentaire, inclureSupprime.toString());
        filterNotes(filtre)
            .then(() => {
                console.log(filtre);
                console.log(noteStore.liensNotes);
                props.functionMaj(noteStore.liensNotes!);
            });
    }
    function handleCriticiteChange(event: string) {
        setCriticite(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, event, visibilite, commentaire, inclureSupprime.toString());
        filterNotes(filtre)
            .then(() => {
                console.log(filtre);
                console.log(noteStore.liensNotes);
                props.functionMaj(noteStore.liensNotes!);
            });
    }
    function handleCommentaireChange(event: React.ChangeEvent<HTMLInputElement>) {
        setCommentaire(event.currentTarget.value);
    }
    function handleSearch(event: string) {
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, criticite, visibilite, commentaire, inclureSupprime.toString());
        filterNotes(filtre)
            .then(() => {
                console.log(filtre);
                console.log(noteStore.liensNotes);
                props.functionMaj(noteStore.liensNotes!);
            });
    }
    async function handleInclureSupprimeChange(event: boolean) {
        setInclureSupprime(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, criticite, visibilite, commentaire, event.toString());
        filterNotes(filtre)
            .then(() => {
                console.log(filtre);
                console.log(noteStore.liensNotes);
                props.functionMaj(noteStore.liensNotes!);
            });
    }

    const resetFiltre = function (localCoucheMetierId: string, localCoucheMetier: string, localStatut: string, localCriticite: string, localVisibilite: string, localCommentaire: string, localInclureSupprime: string): string {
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

        if (localVisibilite != '' && localVisibilite != undefined) {
            filtre = filtre + `Visibilite=${localVisibilite}&`;
        }

        if (localCommentaire != '' && localCommentaire != undefined) {
            filtre = filtre + `Commentaire=${localCommentaire}&`;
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
                    <Label>Visibilite : </Label>
                    <Select
                        title="Visibilite"
                        onChange={handleVisibiliteChange}
                        style={{
                            width: 120,
                        }}
                        allowClear
                        options={[
                            {
                                value: 'manager',
                                label: (
                                    <>
                                        <EyeOutlined style={{ color: "#800020" }} />{" "}Manager
                                    </>
                                )
                            },
                            {
                                value: 'interne',
                                label: (
                                    <>
                                        <EyeOutlined style={{ color: "#DB7093" }} />{" "}Interne
                                    </>
                                )
                            },
                            {
                                value: 'assureur',
                                label: (
                                    <>
                                        <EyeOutlined style={{ color: "#002D62" }} />{" "}Assureur
                                    </>
                                )
                            },
                            {
                                value: 'courtier',
                                label: (
                                    <>
                                        <EyeOutlined style={{ color: "#0066b2" }} />{" "}Courtier
                                    </>
                                )
                            },
                            {
                                value: 'client',
                                label: (
                                    <>
                                        <EyeOutlined style={{ color: "#5072A7" }} />{" "}Client
                                    </>
                                )
                            },
                            {
                                value: 'general',
                                label: (
                                    <>
                                        <EyeOutlined style={{ color: "#6CB4EE" }} />{" "}General
                                    </>
                                )
                            },
                        ]}
                    />
                </Space>
                <Space direction="vertical">
                    <Label>Criticite : </Label>
                    <Select
                        title="Criticite"
                        onChange={handleCriticiteChange}
                        style={{
                            width: 120,
                        }}
                        allowClear
                        options={[
                            {
                                value: 'normal',
                                label: (
                                    <>
                                        <WarningOutlined style={{ color: "lightblue" }} />{" "}Normal
                                    </>
                                )
                            },
                            {
                                value: 'alerte',
                                label: (
                                    <>
                                        <WarningOutlined style={{ color: "gold" }} />{" "}Alerte
                                    </>
                                )
                            },
                            {
                                value: 'important',
                                label: (
                                    <>
                                        <WarningOutlined style={{ color: "orange" }} />{" "}Important
                                    </>
                                )
                            },
                            {
                                value: 'critique',
                                label: (
                                    <>
                                        <WarningOutlined style={{ color: "red" }} />{" "}Critique
                                    </>
                                )
                            },
                        ]}
                    />
                </Space>
                <Space direction="vertical">
                    <Label>Statut : </Label>
                    <Select
                        title="Statut"
                        value={statut}
                        onChange={handleStatutChange}
                        style={{
                            width: 120,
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
                        onChange={handleCommentaireChange}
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
                        title="Afficher les notes supprimees"
                    />
                </Space>
            </Flex>
        </Flex>
    );
});
/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, CloseOutlined } from '@ant-design/icons';
import { Flex, Select, Space, Switch } from 'antd';
import Search from 'antd/es/input/Search';
import { observer } from "mobx-react-lite";
import { useState } from 'react';
import { Label } from 'semantic-ui-react';
import { LienNote } from '../../app/models/notes/LienNote';
import { useStore } from '../../app/stores/Store';
import { criticiteItems } from '../../app/models/notes/NoteCriticite'
import { visibiliteItems } from '../../app/models/notes/NoteVisibilite'
import { statutItems } from '../../app/models/notes/NoteStatut'
import DropdownSelect from '../composants/DropdownSelect';

interface IMyProps { majRender: (liens: LienNote[]) => void, setAfficherSupprimes}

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
                props.majRender(noteStore.liensNotes!);
            });
    }
    function handleVisibiliteChange(event: string) {
        setVisibilite(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, criticite, event, commentaire, inclureSupprime.toString());
        filterNotes(filtre)
            .then(() => {
                console.log(filtre);
                console.log(noteStore.liensNotes);
                props.majRender(noteStore.liensNotes!);
            });
    }
    function handleCriticiteChange(event: string) {
        setCriticite(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, event, visibilite, commentaire, inclureSupprime.toString());
        filterNotes(filtre)
            .then(() => {
                console.log(filtre);
                console.log(noteStore.liensNotes);
                props.majRender(noteStore.liensNotes!);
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
                props.majRender(noteStore.liensNotes!);
            });
    }
    async function handleInclureSupprimeChange(event: boolean) {
        setInclureSupprime(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, criticite, visibilite, commentaire, event.toString());
        filterNotes(filtre)
            .then(() => {
                console.log(filtre);
                console.log(noteStore.liensNotes);
                props.majRender(noteStore.liensNotes!);
            });
    }

    const resetFiltre = function (localCoucheMetierId: string, localCoucheMetier: string, localStatut: string, localCriticite: string, localVisibilite: string, localCommentaire: string, localInclureSupprime: string): string {
        let filtre = "";
        //if (localCoucheMetierId != '' && localCoucheMetierId != undefined) {
        //    filtre = filtre + `coucheMetierId=${localCoucheMetierId}&`;
        //}

        //if (localCoucheMetier != '' && localCoucheMetier != undefined) {
        //    filtre = filtre + `coucheMetier=${localCoucheMetier}&`;
        //}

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
                    <Label>Criticite : </Label>
                    <DropdownSelect element={criticite} value={criticite} items={criticiteItems} onclick={handleCriticiteChange} allowclear={true} />
                    {/*<Select*/}
                    {/*    title="Criticite"*/}
                    {/*    onChange={handleCriticiteChange}*/}
                    {/*    style={{*/}
                    {/*        width: 120,*/}
                    {/*    }}*/}
                    {/*    allowClear*/}
                    {/*    options={criticiteItems}*/}
                    {/*/>*/}
                </Space>
                <Space direction="vertical">
                    <Label>Visibilite : </Label>
                    <DropdownSelect element={visibilite} value={visibilite} items={visibiliteItems} onclick={handleVisibiliteChange} allowclear={true} />
                    {/*<Select*/}
                    {/*    title="Visibilite"*/}
                    {/*    onChange={handleVisibiliteChange}*/}
                    {/*    style={{*/}
                    {/*        width: 120,*/}
                    {/*    }}*/}
                    {/*    allowClear*/}
                    {/*    options={visibiliteItems}*/}
                    {/*/>*/}
                </Space>
                <Space direction="vertical">
                    <Label>Statut : </Label>
                    <DropdownSelect element={statut} value={statut} items={statutItems} onclick={handleStatutChange} allowclear={true} />
                    {/*<Select*/}
                    {/*    title="Statut"*/}
                    {/*    value={statut}*/}
                    {/*    onChange={handleStatutChange}*/}
                    {/*    style={{*/}
                    {/*        width: 120,*/}
                    {/*    }}*/}
                    {/*    allowClear*/}
                    {/*    options={statutItems}*/}
                    {/*/>*/}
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
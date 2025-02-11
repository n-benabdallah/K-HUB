/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, CloseOutlined } from '@ant-design/icons';
import { Flex, Space, Switch } from 'antd';
import Search from 'antd/es/input/Search';
import { observer } from "mobx-react-lite";
import { useState } from 'react';
import { Label } from 'semantic-ui-react';
import { LienNote } from '../../app/models/notes/LienNote';
import { noteCriticiteItems } from '../../app/models/notes/NoteCriticiteEnum';
import { noteStatutItems } from '../../app/models/notes/NoteStatutEnum';
import { noteVisibiliteItems } from '../../app/models/notes/NoteVisibiliteEnum';
import { useStore } from '../../app/stores/Store';
import DropdownSelect from '../composants/DropdownSelect';
import ReturnDiv from '../composants/ReturnDiv';

interface IMyProps {
    setLiensNotes: (arg0: LienNote[] | undefined) => void,
    coucheMetierId: string,
    coucheMetier: string, 
    setAfficherSupprimes: (arg0: boolean) => void
}

export default observer(function FiltrerNotes(props: IMyProps) {

    const { noteStore } = useStore();
    const { filtrerNotesFeature } = noteStore;

    const [visibilite, setVisibilite] = useState("");
    const [criticite, setCriticite] = useState("");
    const [statut, setStatut] = useState("");
    const [commentaire, setCommentaire] = useState("");
    const [coucheMetier, setCoucheMetier] = useState(props.coucheMetier);
    const [coucheMetierId, setCoucheMetierId] = useState(props.coucheMetierId);
    const [module, setModule] = useState("ModuleNotes");
    const [inclureSupprime, setInclureSupprime] = useState(false);

    function handleStatutChange(event: string) {
        setStatut(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, event, criticite, visibilite, commentaire, inclureSupprime.toString());
        filtrerNotesFeature(filtre)
            .then(() => {
                console.log(filtre);
                console.log(noteStore.liensNotes);
                props.setLiensNotes(noteStore.liensNotes);
            });
    }

    function handleVisibiliteChange(event: string) {
        setVisibilite(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, criticite, event, commentaire, inclureSupprime.toString());
        filtrerNotesFeature(filtre)
            .then(() => {
                console.log(filtre);
                console.log(noteStore.liensNotes);
                props.setLiensNotes(noteStore.liensNotes);
            });
    }

    function handleCriticiteChange(event: string) {
        setCriticite(event);
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, event, visibilite, commentaire, inclureSupprime.toString());
        filtrerNotesFeature(filtre)
            .then(() => {
                console.log(filtre);
                console.log(noteStore.liensNotes);
                props.setLiensNotes(noteStore.liensNotes);
            });
    }

    function handleCommentaireChange(event: React.ChangeEvent<HTMLInputElement>) {
        setCommentaire(event.currentTarget.value);
    }

    function handleSearch() {
        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, criticite, visibilite, commentaire, inclureSupprime.toString());
        filtrerNotesFeature(filtre)
            .then(() => {
                console.log(filtre);
                console.log(noteStore.liensNotes);
                props.setLiensNotes(noteStore.liensNotes);
            });
    }

    async function handleInclureSupprimeChange(event: boolean) {
        setInclureSupprime(event);
        props.setAfficherSupprimes(event);

        const filtre = resetFiltre(coucheMetierId, coucheMetier, statut, criticite, visibilite, commentaire, event.toString());
        filtrerNotesFeature(filtre)
            .then(() => {
                console.log(filtre);
                console.log(noteStore.liensNotes);
                props.setLiensNotes(noteStore.liensNotes);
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
        <ReturnDiv
            content={
                <Flex align="center" justify="space-between" style={{ maxWidth: "80%" }}>
                    <Space direction="vertical">
                        <Label>Criticite : </Label>
                        <DropdownSelect
                            element={criticite}
                            value={criticite}
                            items={noteCriticiteItems}
                            onclick={handleCriticiteChange}
                            allowclear={true}
                        />
                    </Space>

                    <Space direction="vertical">
                        <Label>Visibilite : </Label>
                        <DropdownSelect
                            element={visibilite}
                            value={visibilite}
                            items={noteVisibiliteItems}
                            onclick={handleVisibiliteChange}
                            allowclear={true}
                        />
                    </Space>

                    <Space direction="vertical">
                        <Label>Statut : </Label>
                        <DropdownSelect
                            element={statut}
                            value={statut}
                            items={noteStatutItems}
                            onclick={handleStatutChange}
                            allowclear={true}
                        />
                    </Space>

                    <Space direction="vertical">
                        <Label>Mot-cle : </Label>
                        <Search
                            placeholder=""
                            allowClear
                            onChange={handleCommentaireChange}
                            onSearch={handleSearch}
                            style={{ width: "120%" }}
                        />
                    </Space>

                    <Space direction="vertical">
                        <Label><br /></Label>
                        <Switch
                            checkedChildren={<CheckOutlined />}
                            unCheckedChildren={<CloseOutlined />}
                            defaultChecked={false}
                            onChange={e => handleInclureSupprimeChange(e)}
                            title="Afficher les notes supprimees"
                        />
                    </Space>
                </Flex>
            }
        />
    );
});
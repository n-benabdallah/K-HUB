/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, CloseOutlined } from '@ant-design/icons';
import { Flex, Space, Switch } from 'antd';
import Search from 'antd/es/input/Search';
import { observer } from "mobx-react-lite";
import { useState } from 'react';
import DropdownSelect from '../../composants/commun/DropdownSelect';
import ReturnDiv from '../../composants/commun/ReturnDiv';
import { LienNote, FiltrerLienNoteCommand } from '../../services/models/notes/LienNote';
import { LienNoteModuleEnum } from '../../services/models/notes/LienNoteModuleEnum';
import { noteCriticiteItems } from '../../services/models/notes/NoteCriticiteEnum';
import { noteStatutItems } from '../../services/models/notes/NoteStatutEnum';
import { noteVisibiliteItems } from '../../services/models/notes/NoteVisibiliteEnum';
import { useStore } from '../../services/stores/Store';

interface IMyProps {
    setLiensNotes: (arg0: LienNote[] | undefined) => void,
    coucheMetierId: string,
    coucheMetier: string, 
    setAfficherSupprimes: (arg0: boolean) => void
}

export default observer(function FiltrerNotes(props: IMyProps) {

    const { noteStore } = useStore();
    const { filtrerLiensNotesFeature } = noteStore;

    const [visibilite, setVisibilite] = useState("");
    const [criticite, setCriticite] = useState("");
    const [statut, setStatut] = useState("");
    const [commentaire, setCommentaire] = useState("");
    const [coucheMetier, setCoucheMetier] = useState(props.coucheMetier);
    const [coucheMetierId, setCoucheMetierId] = useState(props.coucheMetierId);
    const [module, setModule] = useState(LienNoteModuleEnum.ModuleNotes);
    const [inclureSupprime, setInclureSupprime] = useState(false);

    function handleStatutChange(event: string) {
        setStatut(event);

        const LienNoteFiltre = new FiltrerLienNoteCommand();
        LienNoteFiltre.coucheMetierId = coucheMetierId;
        LienNoteFiltre.coucheMetier = coucheMetier;
        LienNoteFiltre.statut = event;
        LienNoteFiltre.criticite = criticite;
        LienNoteFiltre.visibilite = visibilite;
        LienNoteFiltre.commentaire = commentaire;
        LienNoteFiltre.inclureSupprime = inclureSupprime;
        filtrerLiensNotesFeature(LienNoteFiltre)
            .then(() => {
                console.log(noteStore.liensNotes);
                props.setLiensNotes(noteStore.liensNotes);
            });
    }

    function handleVisibiliteChange(event: string) {
        setVisibilite(event);

        const LienNoteFiltre = new FiltrerLienNoteCommand();
        LienNoteFiltre.coucheMetierId = coucheMetierId;
        LienNoteFiltre.coucheMetier = coucheMetier;
        LienNoteFiltre.statut = statut;
        LienNoteFiltre.criticite = criticite;
        LienNoteFiltre.visibilite = event;
        LienNoteFiltre.commentaire = commentaire;
        LienNoteFiltre.inclureSupprime = inclureSupprime;
        filtrerLiensNotesFeature(LienNoteFiltre)
            .then(() => {
                console.log(noteStore.liensNotes);
                props.setLiensNotes(noteStore.liensNotes);
            });
    }

    function handleCriticiteChange(event: string) {
        setCriticite(event);

        const LienNoteFiltre = new FiltrerLienNoteCommand();
        LienNoteFiltre.coucheMetierId = coucheMetierId;
        LienNoteFiltre.coucheMetier = coucheMetier;
        LienNoteFiltre.statut = statut;
        LienNoteFiltre.criticite = event;
        LienNoteFiltre.visibilite = visibilite;
        LienNoteFiltre.commentaire = commentaire;
        LienNoteFiltre.inclureSupprime = inclureSupprime;
        filtrerLiensNotesFeature(LienNoteFiltre)
            .then(() => {
                console.log(noteStore.liensNotes);
                props.setLiensNotes(noteStore.liensNotes);
            });
    }

    function handleCommentaireChange(event: React.ChangeEvent<HTMLInputElement>) {
        setCommentaire(event.currentTarget.value);
    }

    function handleSearch() {
        const LienNoteFiltre = new FiltrerLienNoteCommand();
        LienNoteFiltre.coucheMetierId = coucheMetierId;
        LienNoteFiltre.coucheMetier = coucheMetier;
        LienNoteFiltre.statut = statut;
        LienNoteFiltre.criticite = criticite;
        LienNoteFiltre.visibilite = visibilite;
        LienNoteFiltre.commentaire = commentaire;
        LienNoteFiltre.inclureSupprime = inclureSupprime;
        filtrerLiensNotesFeature(LienNoteFiltre)
            .then(() => {
                console.log(noteStore.liensNotes);
                props.setLiensNotes(noteStore.liensNotes);
            });
    }

    async function handleInclureSupprimeChange(event: boolean) {
        setInclureSupprime(event);
        props.setAfficherSupprimes(event);

        const LienNoteFiltre = new FiltrerLienNoteCommand();
        LienNoteFiltre.coucheMetierId = coucheMetierId;
        LienNoteFiltre.coucheMetier = coucheMetier;
        LienNoteFiltre.statut = statut;
        LienNoteFiltre.criticite = criticite;
        LienNoteFiltre.visibilite = visibilite;
        LienNoteFiltre.commentaire = commentaire;
        LienNoteFiltre.inclureSupprime = event;
        filtrerLiensNotesFeature(LienNoteFiltre)
            .then(() => {
                console.log(noteStore.liensNotes);
                props.setLiensNotes(noteStore.liensNotes);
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
                <Flex align="center" justify="space-between" style={{ maxWidth: "80%" }}>
                    <Space direction="vertical">
                        <label>Criticite : </label>
                        <DropdownSelect
                            element={criticite}
                            value={criticite}
                            items={noteCriticiteItems}
                            onclick={handleCriticiteChange}
                            allowclear={true}
                        />
                    </Space>

                    <Space direction="vertical">
                        <label>Visibilite : </label>
                        <DropdownSelect
                            element={visibilite}
                            value={visibilite}
                            items={noteVisibiliteItems}
                            onclick={handleVisibiliteChange}
                            allowclear={true}
                        />
                    </Space>

                    <Space direction="vertical">
                        <label>Statut : </label>
                        <DropdownSelect
                            element={statut}
                            value={statut}
                            items={noteStatutItems}
                            onclick={handleStatutChange}
                            allowclear={true}
                        />
                    </Space>

                    <Space direction="vertical">
                        <label>Mot-cle : </label>
                        <Search
                            placeholder=""
                            allowClear
                            onChange={handleCommentaireChange}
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
                            title="Afficher les notes supprimees"
                        />
                    </Space>
                </Flex>
            }
        />
    );
});
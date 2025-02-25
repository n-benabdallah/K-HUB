/* eslint-disable react-refresh/only-export-components */
import { MinusOutlined, PlusOutlined } from '@ant-design/icons';
import { Space } from 'antd';
import { observer } from 'mobx-react-lite';
import { useEffect, useState } from 'react';
import { FiltrerLienNoteCommand } from '../app/models/notes/LienNote';
import { NoteCriticiteEnum } from '../app/models/notes/NoteCriticiteEnum';
import { NoteStatutEnum } from '../app/models/notes/NoteStatutEnum';
import { NoteVisibiliteEnum } from '../app/models/notes/NoteVisibiliteEnum';
import { useStore } from '../app/stores/Store';
import BoutonAction from '../composants/commun/BoutonAction';
import { BoutonShapeEnum, BoutonSizeEnum } from '../composants/commun/BoutonEnum';
import ReturnDiv from '../composants/commun/ReturnDiv';
import CreerNote from '../composants/notes/CreerNote';
import FiltrerNotes from '../composants/notes/FiltrerNotes';
import ListeNotes from '../composants/notes/ListeNotes';
import ModifierNote from '../composants/notes/ModifierNote';

interface IMyProps {
    coucheMetierId: string,
    coucheMetier: string
}

export default observer(function Notes(props: IMyProps) {
    const { noteStore } = useStore();
    const { filtrerLiensNotesFeature } = noteStore;
    const [localLiensNotes, setLocalLiensNotes] = useState(noteStore.liensNotes);
    const [afficherSupprimes, setAfficherSupprimes] = useState(false);
    const [creationNote, setCreationNote] = useState(false);
    const [changeNote, setChangeNote] = useState(false);

    const [visibilite, setVisibilite] = useState<string | NoteVisibiliteEnum | undefined>(noteStore.note?.visibilite?.toString());
    const [criticite, setCriticite] = useState<string | NoteCriticiteEnum | undefined>(noteStore.note?.criticite?.toString());
    const [statut, setStatut] = useState<string | NoteStatutEnum | undefined>(noteStore.note?.statut?.toString());
    const [commentaire, setCommentaire] = useState(noteStore.note?.commentaire);


    useEffect(() => {
        const noteFiltre = new FiltrerLienNoteCommand();
        noteFiltre.coucheMetierId = props.coucheMetierId;
        noteFiltre.coucheMetier = props.coucheMetier;
        noteFiltre.inclureSupprime = false;
        filtrerLiensNotesFeature(noteFiltre)
            .then(() => {
                console.log(noteStore.liensNotes);
                setLocalLiensNotes(noteStore.liensNotes!);
            })
    }, [filtrerLiensNotesFeature])


    const handleChangeClick = () => {
        setStatut(noteStore.lienNote?.note?.statut);
        setCriticite(noteStore.lienNote?.note?.criticite);
        setVisibilite(noteStore.lienNote?.note?.visibilite);
        setCommentaire(noteStore.lienNote?.note?.commentaire);
        setChangeNote(true);
    };

    return (
        <ReturnDiv 
            content={
                <>
                    <Space direction="vertical" style={{ display: 'flex' }}>
                        <div style={{ float: "right" }}>
                            <BoutonAction shape={BoutonShapeEnum.round} size={BoutonSizeEnum.default} content={creationNote ? <MinusOutlined /> : <PlusOutlined />} onClick={() => setCreationNote(!creationNote)} />
                        </div>
                        <CreerNote
                            setLiensNotes={setLocalLiensNotes}
                            coucheMetierId={props.coucheMetierId}
                            coucheMetier={props.coucheMetier}
                            afficherSupprimes={afficherSupprimes}
                            creationNote={creationNote} setCreationNote={setCreationNote}
                        />
                        <FiltrerNotes
                            setLiensNotes={setLocalLiensNotes}
                            coucheMetierId={props.coucheMetierId}
                            coucheMetier={props.coucheMetier}
                            setAfficherSupprimes={setAfficherSupprimes}
                        />
                        <ListeNotes
                            liensNotes={localLiensNotes} setLiensNotes={setLocalLiensNotes}
                            coucheMetierId={props.coucheMetierId}
                            coucheMetier={props.coucheMetier}
                            handleChangeClick={handleChangeClick}
                            afficherSupprimes={afficherSupprimes}
                            actionsDisabeled={false}
                        />
                    </Space>

                    <ModifierNote
                        lienNote={noteStore.lienNote}
                        setLiensNotes={setLocalLiensNotes}
                        coucheMetierId={props.coucheMetierId}
                        coucheMetier={props.coucheMetier}
                        visibilite={visibilite} setVisibilite={setVisibilite}
                        criticite={criticite} setCriticite={setCriticite}
                        statut={statut} setStatut={setStatut}
                        commentaire={commentaire} setCommentaire={setCommentaire}
                        afficherSupprimes={afficherSupprimes}
                        changeNote={changeNote} setChangeNote={setChangeNote}
                    />
                </>
            }
        /> 
    );
});
/* eslint-disable react-refresh/only-export-components */
import { MinusOutlined, PlusOutlined } from '@ant-design/icons';
import { Space } from 'antd';
import { observer } from 'mobx-react-lite';
import { useEffect, useState } from 'react';
import { useStore } from '../../app/stores/Store';
import ActionButton from '../composants/ActionButton';
import CreerNote from './CreerNote';
import FiltrerNotes from './FiltrerNotes';
import ListeNotes from './ListeNotes';
import ModifierNote from './ModifierNote';

interface IMyProps { coucheMetier: string, coucheMetierId: string | undefined }

export default observer(function Notes(props: IMyProps) {
    const { noteStore } = useStore();
    const { filtrerNotesFeature } = noteStore;
    const [localLiensNotes, setLocalLiensNotes] = useState(noteStore.liensNotes);
    const [afficherSupprimes, setAfficherSupprimes] = useState(false);
    const [creationNote, setCreationNote] = useState(false);
    const [changeNote, setChangeNote] = useState(false);

    const [visibilite, setVisibilite] = useState(noteStore.note?.visibilite.toString());
    const [criticite, setCriticite] = useState(noteStore.note?.criticite.toString());
    const [statut, setStatut] = useState(noteStore.note?.statut.toString());
    const [commentaire, setCommentaire] = useState(noteStore.note?.commentaire);


    useEffect(() => {
        filtrerNotesFeature("coucheMetierId=" + props.coucheMetierId + "&coucheMetier=" + props.coucheMetier + "&InclureSupprime=" + false)
        .then(() => {
            console.log(noteStore.liensNotes);
            setLocalLiensNotes(noteStore.liensNotes!);
        })
    }, [filtrerNotesFeature])


    const handleChangeClick = () => {
        setStatut(noteStore.lienNote?.note?.statut);
        setCriticite(noteStore.lienNote?.note?.criticite);
        setVisibilite(noteStore.lienNote?.note?.visibilite);
        setCommentaire(noteStore.lienNote?.note?.commentaire);
        setChangeNote(true);
    };

    return (
        <>
            <Space
                id="space"
                direction="vertical"
                size="middle"
                style={{
                    display: 'flex',
                }}
            >
                <div style={{ position: "absolute", margin: "10px", right: "0px"/* float: "right"/*position: "relative", justifyItems: "right" */ }}>
                    <ActionButton content={creationNote ? <MinusOutlined /> : <PlusOutlined />} onClick={() => setCreationNote(creationNote ? false : true)} shape={"round"} size={undefined} />
                </div>
                <CreerNote setLiensNotes={setLocalLiensNotes} afficherSupprimes={afficherSupprimes} coucheMetier={props.coucheMetier} coucheMetierId={props.coucheMetierId} creationNote={creationNote} setCreationNote={setCreationNote }/>
                <FiltrerNotes setLiensNotes={setLocalLiensNotes} setAfficherSupprimes={setAfficherSupprimes} coucheMetier={props.coucheMetier} coucheMetierId={props.coucheMetierId} />
                <ListeNotes liensNotes={localLiensNotes} setLiensNotes={setLocalLiensNotes} handleChangeClick={handleChangeClick} afficherSupprimes={afficherSupprimes} coucheMetier={props.coucheMetier} coucheMetierId={props.coucheMetierId} />
            </Space>
            <ModifierNote setLiensNotes={setLocalLiensNotes} afficherSupprimes={afficherSupprimes} coucheMetier={props.coucheMetier} coucheMetierId={props.coucheMetierId} lienNote={noteStore.lienNote} changeNote={changeNote} setChangeNote={setChangeNote}
                visibilite={visibilite} setVisibilite={setVisibilite} criticite={criticite} setCriticite={setCriticite} statut={statut} setStatut={setStatut} commentaire={commentaire} setCommentaire={setCommentaire} />
        </>
    );
});
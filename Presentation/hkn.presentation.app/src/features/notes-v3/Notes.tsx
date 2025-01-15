/* eslint-disable react-refresh/only-export-components */
import { MinusOutlined, PlusOutlined } from '@ant-design/icons';
import { Button, Space } from 'antd';
import { observer } from 'mobx-react-lite';
import { useEffect, useState } from 'react';
import { LienNote } from '../../app/models/notes/LienNote';
import { useStore } from '../../app/stores/Store';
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

    function majRender(liens: LienNote[]) {
        setLocalLiensNotes(liens);
    }

    useEffect(() => {
        filtrerNotesFeature("coucheMetierId=" + props.coucheMetierId + "&coucheMetier=" + props.coucheMetier + "&InclureSupprime=" + false)
        .then(() => {
            console.log(noteStore.liensNotes);
            setLocalLiensNotes(noteStore.liensNotes);
            majRender(noteStore.liensNotes!);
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
                <Button id="button" style={{ position: "absolute", margin: "10px", right:"0px", color: creationNote ? "gray" : "green", borderColor: creationNote ? "gray" : "green" }} shape="round" onClick={() => setCreationNote(creationNote ? false : true)}>
                    {creationNote ?
                        <MinusOutlined />
                        : <PlusOutlined />
                    }
                </Button>
                <CreerNote majRender={majRender} afficherSupprimes={afficherSupprimes} coucheMetier={props.coucheMetier} coucheMetierId={props.coucheMetierId} creationNote={creationNote} setCreationNote={setCreationNote }/>
                <FiltrerNotes majRender={majRender} setAfficherSupprimes={setAfficherSupprimes} coucheMetier={props.coucheMetier} coucheMetierId={props.coucheMetierId} />
                <ListeNotes majRender={majRender} localLiensNotes={localLiensNotes} handleChangeClick={handleChangeClick} afficherSupprimes={afficherSupprimes} coucheMetier={props.coucheMetier} coucheMetierId={props.coucheMetierId} />
            </Space>
            <ModifierNote majRender={majRender} afficherSupprimes={afficherSupprimes} coucheMetier={props.coucheMetier} coucheMetierId={props.coucheMetierId} lienNote={noteStore.lienNote} changeNote={changeNote} setChangeNote={setChangeNote}
                visibilite={visibilite} setVisibilite={setVisibilite} criticite={criticite} setCriticite={setCriticite} statut={statut} setStatut={setStatut} commentaire={commentaire} setCommentaire={setCommentaire} />
        </>
    );
});
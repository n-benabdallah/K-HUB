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
import ModalNote from './ModalNote';

interface IMyProps { coucheMetier: string, coucheMetierId: string | undefined }

export default observer(function Notes(props: IMyProps) {
    const { noteStore } = useStore();
    const { filtrerNotesFeature } = noteStore;
    const [localLiensNotes, setLocalLiensNotes] = useState(noteStore.liensNotes);
    const [afficherSupprimes, setAfficherSupprimes] = useState(false);
    const [open, setOpen] = useState(false);
    const [creationNote, setCreationNote] = useState(false);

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
                {creationNote ?
                    <CreerNote majRender={majRender} afficherSupprimes={afficherSupprimes} coucheMetier={props.coucheMetier} coucheMetierId={props.coucheMetierId} />
                    : undefined
                }
                <FiltrerNotes majRender={majRender} setAfficherSupprimes={setAfficherSupprimes} coucheMetier={props.coucheMetier} coucheMetierId={props.coucheMetierId} />
                <ListeNotes majRender={majRender} localLiensNotes={localLiensNotes} setLocalLiensNotes={setLocalLiensNotes} setOpen={setOpen} afficherSupprimes={afficherSupprimes} coucheMetier={props.coucheMetier} coucheMetierId={props.coucheMetierId} />
            </Space>
            <ModalNote majRender={majRender} afficherSupprimes={afficherSupprimes} coucheMetier={props.coucheMetier} coucheMetierId={props.coucheMetierId} lienNote={noteStore.lienNote} openModal={open} setOpenModal={setOpen} />
        </>
    );
});
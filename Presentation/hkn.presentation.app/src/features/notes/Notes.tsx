/* eslint-disable react-refresh/only-export-components */
import { Space } from 'antd';
import { observer } from 'mobx-react-lite';
import { useEffect, useState } from 'react';
import { LienNote } from '../../app/models/notes/LienNote';
import { useStore } from '../../app/stores/Store';
import CreerNote from './CreerNote';
import FiltrerNotes from './FiltrerNotes';
import ListeNotes from './ListeNotes';
import ModalNote from './ModalNote';

interface IMyProps { selectedOption: string, }

export default observer(function Notes(props: IMyProps) {
    const { noteStore } = useStore();
    const { listAllNotes } = noteStore;
    const [localLiensNotes, setLocalLiensNotes] = useState(noteStore.liensNotes);
    //const [localLienNote, setLocalLienNote] = useState(noteStore.liensNotes);
    const [localSelectedOption, setLocalSelectedOption] = useState(props.selectedOption);
    const [afficherSupprimes, setAfficherSupprimes] = useState(false);
    const [open, setOpen] = useState(false);

    if (props.selectedOption != localSelectedOption) {
        listAllNotes(false)
            .then(() => {
                setLocalLiensNotes(noteStore.liensNotes);
                majRender(noteStore.liensNotes!);
            })
        setLocalSelectedOption(props.selectedOption);
    }

    function majRender(liens: LienNote[]) {
        setLocalLiensNotes(liens);
    }

    useEffect(() => {
        listAllNotes(false)
            .then(() => {
                console.log(noteStore.liensNotes);
                setLocalLiensNotes(noteStore.liensNotes);
                majRender(noteStore.liensNotes!);
            })
        setLocalSelectedOption(props.selectedOption);
    }, [listAllNotes])


    return (
        <>
            <Space
                direction="vertical"
                size="middle"
                style={{
                    display: 'flex',
                }}
            >
                <CreerNote majRender={majRender} />
                <FiltrerNotes majRender={majRender} setAfficherSupprimes={setAfficherSupprimes} />
                <ListeNotes majRender={majRender} localLiensNotes={localLiensNotes} setOpen={setOpen} afficherSupprimes={afficherSupprimes} />
            </Space>
            <ModalNote majRender={majRender} afficherSupprimes={afficherSupprimes} lienNote={noteStore.lienNote} openModal={open} setOpenModal={setOpen} />
        </>
    );
});
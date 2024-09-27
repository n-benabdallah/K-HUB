/* eslint-disable react-refresh/only-export-components */
import { WarningOutlined } from '@ant-design/icons';
import { Divider, List, Space } from 'antd';
import { observer } from 'mobx-react-lite';
import { useEffect, useState } from 'react';
import { users } from '../../app/models/Users';
import { LienNote } from '../../app/models/notes/LienNote';
import { criticiteItems } from '../../app/models/notes/NoteCriticite';
import { useStore } from '../../app/stores/Store';
import MenuTroisPoints from '../Composants/MenuTroisPoints';
import CreerNote from './CreerNote';
import FiltrerNotes from './FiltrerNotes';
import ModalNote from './ModalNote';

interface IMyProps { selectedOption: string, }

export default observer(function NotesList(props: IMyProps) {
    const { noteStore } = useStore();
    const { loadNote, updateNote, deleteNote, listAllNotes, restoreNote } = noteStore;
    const [localLiensNotes, setLocalLiensNotes] = useState(noteStore.liensNotes);
    const [localLienNote, setLocalLienNote] = useState(noteStore.liensNotes);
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

    function handleDetailler(id) {
        loadNote(id)
            .then(() => {
                console.log(noteStore.liensNotes);
                setLocalLienNote(noteStore.lienNote);
                setOpen(true);
            })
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

                { /* creer composant*/ }
                <List
                    itemLayout="horizontal"
                    dataSource={localLiensNotes}
                    renderItem={(item, index) => (
                        <div style={{ border: "1px lightgray " + (item.estSupprime ? "dashed " : "solid "), padding: "10px", marginBottom: "10px", borderRadius: "5px", cursor: item.estSupprime ? "not-allowed" : "default "}}>
                            <List.Item
                                actions={[
                                    item.estSupprime ?
                                        <MenuTroisPoints
                                            actions={[
                                                () => restoreNote(item.id)
                                                .then(() => {
                                                    listAllNotes(afficherSupprimes)
                                                    .then(() => {
                                                        majRender(noteStore.liensNotes!);
                                                    })
                                                })]}
                                            items={['Restaurer']} />
                                        : <MenuTroisPoints
                                            actions={[
                                                () => handleDetailler(item.id),
                                                () => deleteNote(item.note.id)
                                                .then(() => {
                                                    listAllNotes(afficherSupprimes)
                                                    .then(() => {
                                                        majRender(noteStore.liensNotes!);
                                                    })
                                                })
                                            ]}
                                            items={['Modifier','Supprimer']}
                                        />
                                ]}
                            >
                                <List.Item.Meta
                                    avatar={
                                        <Space direction="vertical">
                                            <WarningOutlined style={{ color: criticiteItems.find(c => c.label == item.note.criticite)["color"] }} />
                                        </Space>}
                                    title={<a onClick={() => item.estSupprime ? null : handleDetailler(item.id)} style={{ cursor: item.estSupprime ? "not-allowed" : "pointer", fontWeight: "normal" }}>{item.note.statut == "Brouillon" ? <><em style={{color:"gray"}}>{item.note.commentaire}</em></> : item.note.commentaire}</a>}

                                />
                                <Divider type="vertical" />
                                <div style={{ width: "200px" }}>{item.note.visibilite}</div>
                                <Divider type="vertical" />
                                <div style={{ width: "200px" }}>
                                    {users[item.creationUserId] != undefined ? users[item.creationUserId] : item.creationUserId}
                                    <br/>
                                    {item.creationDate.substr(0,10)}
                                </div>
                            </List.Item>
                        </div>
                    )}
                />
            </Space>
            <ModalNote majRender={majRender} setLocalLienNote={setLocalLienNote} afficherSupprimes={afficherSupprimes} lienNote={noteStore.lienNote} openModal={open} setOpenModal={setOpen} />
        </>
    );
});
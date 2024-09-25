/* eslint-disable react-refresh/only-export-components */
import { EllipsisOutlined, EyeOutlined, WarningOutlined } from '@ant-design/icons';
import { Divider, Dropdown, List, Space } from 'antd';
import { observer } from 'mobx-react-lite';
import { useEffect, useState } from 'react';
import { LienNote } from '../../app/models/notes/LienNote';
import { useStore } from '../../app/stores/Store';
import CreerNote from './CreerNote';
import FiltrerNotes from './FiltrerNotes';
import ModalNote from './ModalNote';

interface IMyProps { selectedOption: string, }

const criticiteColors = {
    Normal: "lightblue",
    Alerte: "gold",
    Important: "orange",
    Critique: "red",
};

const criticiteItems = [
    {
        label: 'Normal',
        value: 'Normal',
        key: 'Normal',
        icon: <WarningOutlined style={{ color: criticiteColors["Normal"] }} />,
    },
    {
        label: 'Alerte',
        value: 'Alerte',
        key: 'Alerte',
        icon: <WarningOutlined style={{ color: criticiteColors["Alerte"] }} />,
    },
    {
        label: 'Important',
        value: 'Important',
        key: 'Important',
        icon: <WarningOutlined style={{ color: criticiteColors["Important"] }} />,
    },
    {
        label: 'Critique',
        value: 'Critique',
        key: 'Critique',
        icon: <WarningOutlined style={{ color: criticiteColors["Critique"] }} />,
    },
];

const visibiliteColors = {
    Manager: "#800020",
    Interne: "#DB7093",
    Assureur: "#002D62",
    Courtier: "#0066b2",
    Client: "#5072A7",
    General: "#6CB4EE",
};

const visibiliteItems = [
    {
        label: 'Manager',
        value: 'Manager',
        key: 'Manager',
        icon: <EyeOutlined style={{ color: visibiliteColors["Manager"] }} />,
    },
    {
        label: 'Interne',
        value: 'Interne',
        key: 'Interne',
        icon: <EyeOutlined style={{ color: visibiliteColors["Manager"] }} />,
    },
    {
        label: 'Assureur',
        value: 'Assureur',
        key: 'Assureur',
        icon: <EyeOutlined style={{ color: visibiliteColors["Manager"] }} />,
    },
    {
        label: 'Courtier',
        value: 'Courtier',
        key: 'Courtier',
        icon: <EyeOutlined style={{ color: visibiliteColors["Manager"] }} />,
    },
    {
        label: 'Client',
        value: 'Client',
        key: 'Client',
        icon: <EyeOutlined style={{ color: "#5072A7" }} />,
    },
    {
        label: 'General',
        value: 'General',
        key: 'General',
        icon: <EyeOutlined style={{ color: "#6CB4EE" }} />,
    },
];

const statutItems = [
    {
        label: 'Brouillon',
        value: 'Brouillon',
        key: 'Brouillon',
    },
    {
        label: 'Publie',
        value: 'Publie',
        key: 'Publie',
    },
];

const userIds = {
    "3fa85f64-5717-4562-b3fc-2c963f66afa6": "Jaques",
    "01eea2bd-89f8-4d7b-92cd-1fce8ddd7208": "Daniel",
    "5169e99e-28a5-4d37-c5f0-08dc91d72b61": "Harry",
    "562c1772-06aa-4121-b8cb-692fb72f7229": "Cover",
    "076193ee-adc0-4c1d-8f85-2e9ac8c5a047": "Jean",
    "0beafe91-5fa7-4883-b9b2-3db519260eba": "Peuplu",
    "00000000-0000-0000-0000-000000000000": "Admin"
};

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
                <CreerNote majRender={majRender} criticiteItems={criticiteItems} />
                <FiltrerNotes majRender={majRender} setAfficherSupprimes={setAfficherSupprimes} criticiteItems={criticiteItems} statutItems={statutItems} visibiliteItems={visibiliteItems} />

                <List
                    itemLayout="horizontal"
                    dataSource={localLiensNotes}
                    renderItem={(item, index) => (
                        <div
                            style={{
                                border: "1px lightgray " + (item.estSupprime ? "dashed " : "solid "), padding: "10px", marginBottom: "10px", borderRadius: "5px", cursor: item.estSupprime ? "not-allowed" : "default "
                            }}
                        //onClick={() => handleDetailler(item.id)}
                        >
                            <List.Item
                                actions={[
                                    <Dropdown
                                        placement="top"
                                        dropdownRender={
                                            (menus: ReactNode) => (
                                                <Space direction='vertical' style={{ background: "white", border: "solid lightgray 1px", padding: "10px", borderRadius: "10px" }}>
                                                    {item.estSupprime ?
                                                        <a style={{ color: "black" }} onMouseEnter={(e) => e.currentTarget.style.fontWeight = "bold"} onMouseLeave={(e) => e.currentTarget.style.fontWeight = "normal"} onClick={() =>
                                                            restoreNote(item.id)
                                                            .then(() => {
                                                                listAllNotes(afficherSupprimes)
                                                                .then(() => {
                                                                    majRender(noteStore.liensNotes!);
                                                                })
                                                            })}
                                                        >
                                                            Restaurer
                                                        </a>
                                                        : <>
                                                            <a style={{ color: "black" }} onMouseEnter={(e) => e.currentTarget.style.fontWeight = "bold"} onMouseLeave={(e) => e.currentTarget.style.fontWeight = "normal"} onClick={() => handleDetailler(item.id)}>
                                                                Modifier
                                                            </a>
                                                            <a style={{ color: "black" }} onMouseEnter={(e) => e.currentTarget.style.fontWeight = "bold"} onMouseLeave={(e) => e.currentTarget.style.fontWeight = "normal"} onClick={() => {
                                                                deleteNote(item.note.id)
                                                                .then(() => {
                                                                    listAllNotes(afficherSupprimes)
                                                                    .then(() => {
                                                                        majRender(noteStore.liensNotes!);
                                                                        //setToDelete(false);
                                                                    })
                                                                })
                                                            }}>
                                                                Supprimer
                                                            </a>
                                                        </>
                                                    }
                                                </Space>
                                            )}>
                                        <a>
                                            <EllipsisOutlined />
                                        </a>
                                    </Dropdown>
                                ]}
                            >
                                <List.Item.Meta
                                    avatar={
                                        <Space direction="vertical">
                                            <WarningOutlined style={{ color: criticiteColors[item.note.criticite] }} />
                                        </Space>}
                                    title={<a onClick={() => item.estSupprime ? null : handleDetailler(item.id)} style={{ cursor: item.estSupprime ? "not-allowed" : "pointer", fontWeight: "normal" }}>{item.note.statut == "Brouillon" ? <><em style={{color:"gray"}}>{item.note.commentaire}</em></> : item.note.commentaire}</a>}

                                />
                                <Divider type="vertical" />
                                <div style={{ width: "200px" }}>{item.note.visibilite}</div>
                                <Divider type="vertical" />
                                <div style={{ width: "200px" }}>
                                    {userIds[item.creationUserId] != undefined ? userIds[item.creationUserId] : item.creationUserId}
                                    <br/>
                                    {item.creationDate.substr(0,10)}
                                </div>
                            </List.Item>
                        </div>
                    )}
                />
            </Space>
            <ModalNote majRender={majRender} setLocalLienNote={setLocalLienNote} afficherSupprimes={afficherSupprimes} lienNote={noteStore.lienNote} openModal={open} setOpenModal={setOpen} criticiteItems={criticiteItems} criticiteColors={criticiteColors} userIds={userIds} />
        </>
    );
});
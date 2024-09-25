/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, DownOutlined, EyeOutlined, UndoOutlined, WarningOutlined } from "@ant-design/icons";
import { Button, Card, Dropdown, Form, Input, message, Space } from 'antd';
import { observer } from "mobx-react-lite";
import { SetStateAction, useEffect, useState } from "react";
import { LienNote } from "../../app/models/notes/LienNote";
import { ModifierNoteCommand, Note } from "../../app/models/notes/Note";
import { NoteCriticite } from "../../app/models/notes/NoteCriticite";
import { NoteVisibilite } from "../../app/models/notes/NoteVisibilite";
import { useStore } from "../../app/stores/Store";
import TimerButton from "./TimerButton";



const { TextArea } = Input;

const criticiteItems = [
    {
        label: 'Normal',
        key: 'Normal',
        icon: <WarningOutlined style={{ color: "lightblue" }} />,
    },
    {
        label: 'Alerte',
        key: 'Alerte',
        icon: <WarningOutlined style={{ color: "gold" }} />,
    },
    {
        label: 'Important',
        key: 'Important',
        icon: <WarningOutlined style={{ color: "orange" }} />,
    },
    {
        label: 'Critique',
        key: 'Critique',
        icon: <WarningOutlined style={{ color: "red" }} />,
    },
];

const visibiliteItems = [
    {
        label: 'Manager',
        key: 'Manager',
        icon: <EyeOutlined style={{ color: "#800020" }} />,
    },
    {
        label: 'Interne',
        key: 'Interne',
        icon: <EyeOutlined style={{ color: "#DB7093" }} />,
    },
    {
        label: 'Assureur',
        key: 'Assureur',
        icon: <EyeOutlined style={{ color: "#002D62" }} />,
    },
    {
        label: 'Courtier',
        key: 'Courtier',
        icon: <EyeOutlined style={{ color: "#0066b2" }} />,
    },
    {
        label: 'Client',
        key: 'Client',
        icon: <EyeOutlined style={{ color: "#5072A7" }} />,
    },
    {
        label: 'General',
        key: 'General',
        icon: <EyeOutlined style={{ color: "#6CB4EE" }} />,
    },
];


interface IMyProps { idNote: string, isDeleted: boolean, functionMaj: (liens: LienNote[]) => void  }

export default observer(function AfficherNote(props: IMyProps) {
    
    const { noteStore } = useStore();
    const { loadNote, updateNote, deleteNote, listAllNotes, publishNote, restoreNote } = noteStore;
    const id = props.idNote;
    const [isDeleted, setIsDeleted] = useState(props.isDeleted);
    const [toDelete, setToDelete] = useState(false);
    const [localNote, setLocalNote] = useState(noteStore.note);

    const [changeNote, setChangeNote] = useState(false)
    const [visibilite, setVisibilite] = useState(noteStore.note?.visibilite.toString());
    const [criticite, setCriticite] = useState(noteStore.note?.criticite.toString());
    const [statut, setStatut] = useState(noteStore.note?.statut.toString());
    const [commentaire, setCommentaire] = useState(noteStore.note?.commentaire);


    const handleCriticiteMenuClick = (e: { key: SetStateAction<string>; }) => {
        const updatedNote = new Note(localNote);
        updatedNote.criticite = NoteCriticite[e.key! as keyof typeof NoteCriticite]!;

        const command = new ModifierNoteCommand();
        command.note = updatedNote;
        updateNote(command)
            .then(() => {
                setLocalNote(noteStore.note);
                setCriticite(noteStore.note?.criticite);
                message.info('Le niveau de criticite est passe a ' + e.key);
            });
    };
    const criticiteMenuProps = {
        items: criticiteItems,
        onClick: handleCriticiteMenuClick,
    };

    const handleVisibiliteMenuClick = (e: { key: SetStateAction<string>; }) => {
        const updatedNote = new Note(localNote);
        updatedNote.visibilite = NoteVisibilite[e.key! as keyof typeof NoteVisibilite]!;

        const command = new ModifierNoteCommand();
        command.note = updatedNote;
        updateNote(command)
            .then(() => {
                setLocalNote(noteStore.note);
                setVisibilite(noteStore.note?.visibilite);
                message.info('Vous avez selectionne le niveau de visibilite ' + e.key);
            });
    };
    const visibiliteMenuProps = {
        items: visibiliteItems,
        onClick: handleVisibiliteMenuClick,
    };

    const handleCommentaireChange = (event: React.ChangeEvent<HTMLTextAreaElement>) => {
        setCommentaire(event.currentTarget.value);
    }

    const validerCommentaireChange = () => {
        console.log(commentaire);
        const updatedNote = new Note(localNote);
        updatedNote.commentaire = commentaire!;

        const command = new ModifierNoteCommand();
        command.note = updatedNote;
        updateNote(command)
        .then(() => {
            setLocalNote(noteStore.note);
            setCommentaire(noteStore.note?.commentaire);
            setChangeNote(false);
        });
    }

    useEffect(() => {
        if (id)
            loadNote(id)
                .then(() => {
                    console.log(noteStore.note);
                    setLocalNote(noteStore.note);
                    setVisibilite(noteStore.note?.visibilite.toString());
                    setCriticite(noteStore.note?.criticite.toString());
                    setStatut(noteStore.note?.statut.toString());
                    setCommentaire(noteStore.note?.commentaire);
                    setIsDeleted(props.isDeleted);
                })

    }, [id, loadNote])

    return ( // TODO : ajouter auteur et date de la note à gauche
        <>
            <Form
                name="layout-multiple-horizontal"
                layout="horizontal"
                style={{ maxWidth: 600 }}
                labelCol={{
                    span: 4,
                }}
                wrapperCol={{
                    span: 24,
                }}
            > 
                <Card
                    hoverable={!isDeleted && !toDelete}
                    size="small"
                    style={{
                        width: 800,
                        cursor: isDeleted || toDelete ? "not-allowed" : "default"
                    }}
                    title={
                        //<Flex gap="middle" justify="flex-end">
                        <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'right', alignItems: 'flex-end', paddingTop: "10px" }}>
                            <Form.Item>
                                <Dropdown menu={criticiteMenuProps} disabled={isDeleted || toDelete}>
                                    <Button value={criticite}>
                                        <Space>
                                            <WarningOutlined style={{ color: criticiteItems.find(e => e.key == criticite)?.icon.props.style.color }} />
                                            <DownOutlined />
                                        </Space>
                                    </Button>
                                </Dropdown>
                            </Form.Item>
                            <Form.Item>
                                <Dropdown menu={visibiliteMenuProps} disabled={isDeleted || toDelete}>
                                    <Button value={visibilite}>
                                        <Space>
                                            <EyeOutlined style={{ color: visibiliteItems.find(e => e.key == visibilite)?.icon.props.style.color }} />
                                            <DownOutlined />
                                        </Space>
                                    </Button>
                                </Dropdown>
                            </Form.Item>
                            {localNote?.statut == 'Brouillon' ?
                                <Form.Item>
                                    <Button size="middle" disabled={isDeleted || toDelete}  shape="circle" style={{ borderColor: "green" }} onClick={() =>
                                        publishNote(localNote.id)
                                        .then(() => {
                                            setLocalNote(noteStore.note);
                                        })}
                                    >
                                        <CheckOutlined style={{ color: 'green' }} />
                                    </Button>
                                </Form.Item>
                                : <></>
                            }
                            <Form.Item>
                                {isDeleted ?
                                    <Button shape="circle" style={{ borderColor: "darkorange" }} onClick={() =>
                                        restoreNote(id)
                                            .then(() => {
                                                setLocalNote(noteStore.note);
                                                setIsDeleted(false);
                                            })}
                                    >
                                        <UndoOutlined style={{ color: 'darkorange' }} />
                                    </Button>
                                    :
                                    <TimerButton timer={10} whileWaiting={setToDelete} onClick={() =>
                                        deleteNote(id)
                                            .then(() => {
                                                listAllNotes(false) // TODO: recuperer le bool d'affichage des supprimes et le passer ici
                                                    .then(() => {
                                                        props.functionMaj(noteStore.liensNotes!);
                                                    })
                                            })}
                                    />
                                }
                            </Form.Item>
                        </Space>
                    }
                >
                    {changeNote ?
                        <>
                            <Form.Item>
                                <TextArea showCount disabled={isDeleted || toDelete} maxLength={200} rows={4} onChange={handleCommentaireChange} value={commentaire} />
                            </Form.Item>
                            <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'right' }}>
                                <Form.Item>
                                    <Button value="Annuler" disabled={isDeleted || toDelete}  onClick={() => { setCommentaire(localNote?.commentaire); setChangeNote(false) }}>Annuler</Button>
                                </Form.Item>
                                <Form.Item>
                                    <Button value="Enregistrer" disabled={isDeleted || toDelete}  onClick={validerCommentaireChange}>Valider</Button>
                                </Form.Item>
                            </Space>
                        </>
                        :
                        <p onDoubleClick={() => isDeleted || toDelete ? null : setChangeNote(true)} style={{ color: localNote?.statut == 'Brouillon' ? 'gray' : 'black', fontStyle: localNote?.statut == 'Brouillon' ? 'italic' : 'normal' }}>{commentaire}</p>
                    } 
                </Card>
            </Form>
        </>
    );
});
/* eslint-disable react-refresh/only-export-components */
import { CaretDownOutlined, CaretUpOutlined, CheckOutlined, CloseOutlined, EditOutlined, EyeOutlined, WarningOutlined } from "@ant-design/icons";
import { Button, Divider, Form, message, Modal, Space } from "antd";
import TextArea from "antd/es/input/TextArea";
import { observer } from "mobx-react-lite";
import { SetStateAction, useState } from "react";
import { LienNote } from "../../app/models/notes/LienNote";
import { ModifierNoteCommand, Note } from "../../app/models/notes/Note";
import { noteCriticiteItems } from '../../app/models/notes/NoteCriticite';
import { noteVisibiliteItems } from '../../app/models/notes/NoteVisibilite';
import { useStore } from "../../app/stores/Store";
import DropdownSelect from "../composants/DropdownSelect";
import TimerButton from "../composants/TimerButton";

interface IMyProps { majRender: (liens: LienNote[]) => void, afficherSupprimes: boolean, coucheMetier : string, coucheMetierId : string | undefined, lienNote: LienNote | undefined, openModal: boolean, setOpenModal }

export default observer(function ModalNote(props: IMyProps) {
    const { noteStore } = useStore();
    const { modifierNoteFeature, supprimerNoteFeature, filtrerNotesFeature } = noteStore;
    const [toDelete, setToDelete] = useState(false);
    const [changeNote, setChangeNote] = useState(false);
    const [afficheDetails, setAfficheDetails] = useState(false);

    const [visibilite, setVisibilite] = useState(noteStore.note?.visibilite.toString());
    const [criticite, setCriticite] = useState(noteStore.note?.criticite.toString());
    const [statut, setStatut] = useState(noteStore.note?.statut.toString());
    const [commentaire, setCommentaire] = useState(noteStore.note?.commentaire);
    

    const handleStatutMenuClick = (e: { key: SetStateAction<string>; }) => {
        setStatut(e);
        message.info('Vous avez selectionne le statut ' + e);
    };
    
    const handleCriticiteMenuClick = (e: { key: SetStateAction<string>; }) => {
        setCriticite(e);
        message.info('Vous avez selectionne le niveau de criticite ' + e);
    }; 

    const handleVisibiliteMenuClick = (e: { key: SetStateAction<string>; }) => {
        setVisibilite(e);
        message.info('Vous avez selectionne le niveau de visibilite ' + e);
    }; 

    const handleCommentaireChange = (event: React.ChangeEvent<HTMLTextAreaElement>) => {
        setCommentaire(event.currentTarget.value);
    }

    const handleCancel = () => {
        setToDelete(false);
        setChangeNote(false);
        props.setOpenModal(false);
        setAfficheDetails(false);
    };

    const handleChangeClick = () => {
        setStatut(props.lienNote?.note?.statut);
        setCriticite(props.lienNote?.note?.criticite);
        setVisibilite(props.lienNote?.note?.visibilite);
        setCommentaire(props.lienNote?.note?.commentaire);
        setChangeNote(true);
    };

    const handleChangeCancel = () => {
        setStatut(props.lienNote?.note?.statut);
        setCriticite(props.lienNote?.note?.criticite);
        setVisibilite(props.lienNote?.note?.visibilite);
        setCommentaire(props.lienNote?.note?.commentaire);
        setChangeNote(false);
    };

    const handleChangeValidate = () => {
        const updatedNote = new Note(props.lienNote?.note);
        updatedNote.statut = statut;
        updatedNote.criticite = criticite;
        updatedNote.visibilite = visibilite;
        updatedNote.commentaire = commentaire;
        const command = new ModifierNoteCommand();
        command.note = updatedNote;
        modifierNoteFeature(command)
        .then(() => {
            message.info('Note mise a jour');
            //props.setLocalLienNote(noteStore.lienNote);
            filtrerNotesFeature("coucheMetierId=" + props.coucheMetierId + "&coucheMetier=" + props.coucheMetier + "&InclureSupprime=" + (props.afficherSupprimes == undefined ? false : props.afficherSupprimes))
            .then(() => {
                props.majRender(noteStore.liensNotes!);
                setChangeNote(false);
                props.setOpenModal(false);
            })
        });
    };

    return (
        <>
            <Modal
                open={props.openModal}
                afterOpenChange={handleChangeCancel}
                width="750px"
                title={
                    <>
                        <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'right' }}>
                            {changeNote ?
                                <Form.Item>
                                    <DropdownSelect element={statut} value={statut} items={[{ value: 'Publie', label: 'Publie', key: 'Publie' },]} onclick={handleStatutMenuClick} allowclear={false} />
                                </Form.Item>
                                :
                                <Form.Item>
                                    <Space >
                                        {statut == "Brouillon" ?
                                            <p style={{ padding: "5px", transform: "translate(82px, 20px)", color: "gray", fontWeight: "normal" }}>{props.lienNote?.creationDate?.substr(0, 10)}</p>
                                            : <p style={{ padding: "5px", transform: "translate(72px, 20px)", color: "gray", fontWeight: "normal" }}>{props.lienNote?.note?.publicationDate?.substr(0, 10)}</p>
                                        }
                                        <p style={{ padding: "5px" }}>{statut}</p>
                                    </Space>
                                </Form.Item>
                            }
                            <Form.Item>
                                <Divider type="vertical" />
                            </Form.Item>
                            {changeNote ?
                                <Form.Item>
                                    <DropdownSelect element={visibilite} value={visibilite} items={noteVisibiliteItems} onclick={handleVisibiliteMenuClick} allowclear={false} />
                                </Form.Item>
                                :
                                <Form.Item>
                                    <Space>
                                        <EyeOutlined style={{ color: noteVisibiliteItems.find(c => c.label == visibilite) != undefined ? noteVisibiliteItems.find(c => c.label == visibilite)["color"] : "black" }} />
                                        <p style={{ padding: "5px" }}>{visibilite}</p>
                                    </Space>
                                </Form.Item>
                            }
                            <Form.Item>
                                <Divider type="vertical" />
                            </Form.Item>
                            {changeNote ?
                                <Form.Item>
                                    <DropdownSelect element={criticite} value={criticite} items={noteCriticiteItems} onclick={handleCriticiteMenuClick} allowclear={false} />
                                </Form.Item>
                                :
                                <Form.Item>
                                    <Space>
                                        <WarningOutlined style={{ color: noteCriticiteItems.find(c => c.label == criticite) != undefined ? noteCriticiteItems.find(c => c.label==criticite)["color"] : "black" }} />
                                        <p style={{ padding: "5px" }}>{criticite}</p>
                                    </Space>
                                </Form.Item>
                            }
                            <Form.Item>
                                <Divider type="vertical" />
                            </Form.Item>
                            {changeNote ?
                                <Form.Item>
                                    <Button shape="circle" style={{ borderColor: "green" }} onClick={handleChangeValidate}>
                                        <CheckOutlined style={{ color: "green" }} />
                                    </Button>
                                </Form.Item>
                                :
                                <Form.Item>
                                    <Button shape="circle" style={{ borderColor: "darkorange" }} onClick={handleChangeClick}>
                                        <EditOutlined style={{ color: "darkorange" }} />
                                    </Button>
                                </Form.Item>
                            }
                            {changeNote ?
                                <Form.Item>
                                    <Button shape="circle" style={{ borderColor: "gray" }} onClick={handleChangeCancel}>
                                        <CloseOutlined style={{ color: "gray" }} />
                                    </Button>
                                </Form.Item>
                                :
                                <Form.Item>
                                    <TimerButton timer={10} whileWaiting={setToDelete} onClick={() =>
                                        supprimerNoteFeature(props.lienNote?.note?.id)
                                        .then(() => {
                                            filtrerNotesFeature("coucheMetierId=" + props.coucheMetierId + "&coucheMetier=" + props.coucheMetier + "&InclureSupprime=" + (props.afficherSupprimes == undefined ? false : props.afficherSupprimes))
                                            .then(() => {
                                                props.majRender(noteStore.liensNotes!);
                                                handleCancel();
                                            })
                                        })}
                                    />
                                </Form.Item>
                            }
                        </Space>
                    </>
                }
                onCancel={handleCancel}
                closable={false}
                footer={[
                    <>
                        {afficheDetails ?
                            <Button type="text" onClick={() => setAfficheDetails(false)}><CaretUpOutlined /></Button>
                            : <Button type="text" onClick={() => setAfficheDetails(true)}><CaretDownOutlined /></Button>
                        }
                        {afficheDetails ?
                            <Form.Item>
                                <div style={{ textAlign: "start", backgroundColor: "lightGray", padding: "10px", border: "solid 0.5px gray" }}>
                                    <p>ApplicationId : {props.lienNote?.note?.id}</p>
                                    <p>ModuleId : {props.lienNote?.note?.moduleId}</p>
                                    <p>Date de creation : {props.lienNote?.creationDate}</p>
                                    <p>Date de derniere modification : {props.lienNote?.modificationDate}</p>
                                    <p>Date de suppression : {props.lienNote?.suppressionDate}</p>
                                    <p>Creation user : {props.lienNote?.creationUserId}</p>
                                    <p>Suppression user : {props.lienNote?.suppressionUserId}</p>
                                    <p>Est supprime : {props.lienNote?.estSupprime}</p>
                                    <p>Suppression token : {props.lienNote?.suppressionToken}</p>
                                </div>
                            </Form.Item>
                            :
                            <></>
                        }
                    </>
                ]}
            >
                {changeNote?
                    <>
                        <Form.Item>
                            <TextArea showCount disabled={props.lienNote?.estSupprime || toDelete} maxLength={200} rows={4} onChange={handleCommentaireChange} value={commentaire} />
                        </Form.Item>
                    </>
                    :
                    <Form.Item>
                        {commentaire}
                    </Form.Item>
                }
            </Modal>
        </>
    );
});



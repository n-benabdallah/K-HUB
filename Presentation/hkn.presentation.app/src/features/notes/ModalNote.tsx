import { CaretDownOutlined, CaretUpOutlined, CheckOutlined, CloseOutlined, DownOutlined, EditOutlined, EyeOutlined, WarningOutlined } from "@ant-design/icons";
import { Button, Divider, Dropdown, Form, message, Modal, Space } from "antd";
import TextArea from "antd/es/input/TextArea";
import { SetStateAction, useState } from "react";
import { LienNote } from "../../app/models/notes/LienNote";
import { ModifierNoteCommand, Note } from "../../app/models/notes/Note";
import { useStore } from "../../app/stores/Store";
import TimerButton from "../composants/TimerButton";
import { criticiteItems } from '../../app/models/notes/NoteCriticite'
import { visibiliteItems } from '../../app/models/notes/NoteVisibilite'
import DropdownSelect from "../composants/DropdownSelect";

interface IMyProps { majRender: (liens: LienNote[]) => void, afficherSupprimes: boolean, lienNote: LienNote, openModal: boolean, setOpenModal }

const ModalNote: React.FC = (props: IMyProps) => {
    const { noteStore } = useStore();
    const { updateNote, deleteNote, listAllNotes } = noteStore;
    const [toDelete, setToDelete] = useState(false);
    const [changeNote, setChangeNote] = useState(false);
    const [afficheDetails, setAfficheDetails] = useState(false);

    const [visibilite, setVisibilite] = useState(noteStore.note?.visibilite.toString());
    const [criticite, setCriticite] = useState(noteStore.note?.criticite.toString());
    const [statut, setStatut] = useState(noteStore.note?.statut.toString());
    const [commentaire, setCommentaire] = useState(noteStore.note?.commentaire);
    

    const handleStatutMenuClick = (e: { key: SetStateAction<string>; }) => {
        setStatut(e.key);
        message.info('Vous avez selectionne le statut ' + e.key);
    };
    const statutMenuProps = {
        items: [
            { value: 'Publie', label: 'Publie', key: 'Publie' },
        ],
        onClick: handleStatutMenuClick,
    };

    const handleCriticiteMenuClick = (e: { key: SetStateAction<string>; }) => {
        setCriticite(e.key);
        message.info('Vous avez selectionne le niveau de criticite ' + e.key);
    };
    const criticiteMenuProps = {
        items: criticiteItems,
        onClick: handleCriticiteMenuClick,
    };

    const handleVisibiliteMenuClick = (e: { key: SetStateAction<string>; }) => {
        setVisibilite(e.key);
        message.info('Vous avez selectionne le niveau de visibilite ' + e.key);
    };
    const visibiliteMenuProps = {
        items: visibiliteItems,
        onClick: handleVisibiliteMenuClick,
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
        updatedNote.commentaire = commentaire;
        const command = new ModifierNoteCommand();
        command.note = updatedNote;
        updateNote(command)
        .then(() => {
            message.info('Note mise a jour');
            //props.setLocalLienNote(noteStore.lienNote);
            listAllNotes(props.afficherSupprimes)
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
                                    <DropdownSelect element={statut} value={statut} elementMenuProps={statutMenuProps} />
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
                                    <DropdownSelect element={visibilite} value={visibilite} elementMenuProps={visibiliteMenuProps} />
                                </Form.Item>
                                :
                                <Form.Item>
                                    <Space>
                                        <EyeOutlined style={{ color: visibiliteItems.find(c => c.label == visibilite) != undefined ? visibiliteItems.find(c => c.label == visibilite)["color"] : "black" }} />
                                        <p style={{ padding: "5px" }}>{visibilite}</p>
                                    </Space>
                                </Form.Item>
                            }
                            <Form.Item>
                                <Divider type="vertical" />
                            </Form.Item>
                            {changeNote ?
                                <Form.Item>
                                    <DropdownSelect element={criticite} value={criticite} elementMenuProps={criticiteMenuProps} />
                                </Form.Item>
                                :
                                <Form.Item>
                                    <Space>
                                        <WarningOutlined style={{ color: criticiteItems.find(c => c.label == criticite) != undefined ? criticiteItems.find(c => c.label==criticite)["color"] : "black" }} />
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
                                        deleteNote(props.lienNote?.note?.id)
                                        .then(() => {
                                            listAllNotes(props.afficherSupprimes)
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
};

export default ModalNote;


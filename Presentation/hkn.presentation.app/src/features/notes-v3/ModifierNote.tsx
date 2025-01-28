/* eslint-disable react-refresh/only-export-components */
import { CaretDownOutlined, CaretUpOutlined } from "@ant-design/icons";
import { Button, Drawer, Flex, Form, message } from "antd";
import TextArea from "antd/es/input/TextArea";
import { observer } from "mobx-react-lite";
import { SetStateAction, useState } from "react";
import { LienNote } from "../../app/models/notes/LienNote";
import { ModifierNoteCommand, Note } from "../../app/models/notes/Note";
import { noteCriticiteItems } from '../../app/models/notes/NoteCriticite';
import { noteVisibiliteItems } from '../../app/models/notes/NoteVisibilite';
import { useStore } from "../../app/stores/Store";
import ActionButton from "../composants/ActionButton";
import DropdownSelect from "../composants/DropdownSelect";
import NeutralButton from "../composants/NeutralButton";

interface IMyProps {
    setLiensNotes, afficherSupprimes: boolean, coucheMetier: string, coucheMetierId: string | undefined, lienNote: LienNote | undefined, changeNote: boolean, setChangeNote,
    visibilite, setVisibilite, criticite, setCriticite, statut, setStatut, commentaire, setCommentaire
}

export default observer(function ModalNote(props: IMyProps) {
    const { noteStore } = useStore();
    const { modifierNoteFeature, filtrerNotesFeature } = noteStore;
    const [toDelete, setToDelete] = useState(false);
    const [afficheDetails, setAfficheDetails] = useState(false);    

    const handleStatutMenuClick = (e: { key: SetStateAction<string>; }) => {
        props.setStatut(e);
        message.info('Vous avez selectionne le statut ' + e);
    };
    
    const handleCriticiteMenuClick = (e: { key: SetStateAction<string>; }) => {
        props.setCriticite(e);
        message.info('Vous avez selectionne le niveau de criticite ' + e);
    }; 

    const handleVisibiliteMenuClick = (e: { key: SetStateAction<string>; }) => {
        props.setVisibilite(e);
        message.info('Vous avez selectionne le niveau de visibilite ' + e);
    }; 

    const handleCommentaireChange = (event: React.ChangeEvent<HTMLTextAreaElement>) => {
        props.setCommentaire(event.currentTarget.value);
    }

    const handleChangeCancel = () => {
        setToDelete(false);
        setAfficheDetails(false);

        props.setStatut(props.lienNote?.note?.statut);
        props.setCriticite(props.lienNote?.note?.criticite);
        props.setVisibilite(props.lienNote?.note?.visibilite);
        props.setCommentaire(props.lienNote?.note?.commentaire);
        props.setChangeNote(false);
    };

    const handleChangeValidate = () => {
        const updatedNote = new Note(props.lienNote?.note);
        updatedNote.statut = props.statut;
        updatedNote.criticite = props.criticite;
        updatedNote.visibilite = props.visibilite;
        updatedNote.commentaire = props.commentaire;
        const command = new ModifierNoteCommand();
        command.note = updatedNote;
        modifierNoteFeature(command)
        .then(() => {
            message.info('Note mise a jour');
            //props.setLocalLienNote(noteStore.lienNote);
            filtrerNotesFeature("coucheMetierId=" + props.coucheMetierId + "&coucheMetier=" + props.coucheMetier + "&InclureSupprime=" + (props.afficherSupprimes == undefined ? false : props.afficherSupprimes))
            .then(() => {
                props.setLiensNotes(noteStore.liensNotes);
                props.setChangeNote(false);
            })
        });
    };

    return (
        <>  
            <Drawer
                title={props.changeNote ? "Modifier note" : undefined}
                placement="right"
                onClose={handleChangeCancel}
                open={props.changeNote}
                closable={false}
                width={600}
                footer={
                    <Flex justify="space-between">
                        <NeutralButton content={"Annuler"} size="large" onClick={handleChangeCancel} shape={undefined} disabled={undefined} />
                        <ActionButton content={"Valider"} size="large" onClick={handleChangeValidate} shape={undefined} />
                    </Flex>
                }
            >
                <Form.Item>
                    <DropdownSelect element={props.statut} value={props.statut} items={[{ value: 'Publie', label: 'Publie', key: 'Publie' },]} onclick={handleStatutMenuClick} />
                </Form.Item>
                <Form.Item>
                    <DropdownSelect element={props.visibilite} value={props.visibilite} items={noteVisibiliteItems} onclick={handleVisibiliteMenuClick} />
                </Form.Item>
                <Form.Item>
                    <DropdownSelect element={props.criticite} value={props.criticite} items={noteCriticiteItems} onclick={handleCriticiteMenuClick} />
                </Form.Item>
                <Form.Item>
                    <TextArea showCount disabled={props.lienNote?.estSupprime || toDelete} maxLength={200} rows={4} onChange={handleCommentaireChange} value={props.commentaire} />
                </Form.Item>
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
            </Drawer>
        </>
    );
});



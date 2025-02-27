/* eslint-disable react-refresh/only-export-components */
import { CaretDownOutlined, CaretUpOutlined } from "@ant-design/icons";
import { Button, Drawer, Flex, Form, message } from "antd";
import TextArea from "antd/es/input/TextArea";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import BoutonAction from "../../composants/commun/BoutonAction";
import { BoutonShapeEnum, BoutonSizeEnum } from "../../composants/commun/BoutonEnum";
import BoutonNeutre from "../../composants/commun/BoutonNeutre";
import DropdownSelect from "../../composants/commun/DropdownSelect";
import ReturnDiv from "../../composants/commun/ReturnDiv";
import { LienNote, FiltrerLienNoteCommand } from "../../services/models/notes/LienNote";
import { Note, ModifierNoteCommand } from "../../services/models/notes/Note";
import { NoteCriticiteEnum, noteCriticiteItems } from "../../services/models/notes/NoteCriticiteEnum";
import { NoteStatutEnum, noteStatutItems } from "../../services/models/notes/NoteStatutEnum";
import { NoteVisibiliteEnum, noteVisibiliteItems } from "../../services/models/notes/NoteVisibiliteEnum";
import { useStore } from "../../services/stores/Store";
interface IMyProps {
    lienNote: LienNote | undefined, 
    setLiensNotes: (arg0: LienNote[] | undefined) => void,
    coucheMetierId: string | undefined,
    coucheMetier: string,
    visibilite: string | NoteVisibiliteEnum | undefined, setVisibilite: (arg0: string | NoteVisibiliteEnum | undefined) => void,
    criticite: string | NoteCriticiteEnum | undefined, setCriticite: (arg0: string | NoteCriticiteEnum | undefined) => void,
    statut: string | NoteStatutEnum | undefined, setStatut: (arg0: string | NoteStatutEnum | undefined) => void,
    commentaire: string | undefined, setCommentaire: (arg0: string | undefined) => void
    afficherSupprimes: boolean,
    changeNote: boolean, setChangeNote: (arg0: boolean) => void    
}

export default observer(function ModalNote(props: IMyProps) {
    const { noteStore } = useStore();
    const { modifierNoteFeature, filtrerLiensNotesFeature } = noteStore;
    const [toDelete, setToDelete] = useState(false);
    const [afficheDetails, setAfficheDetails] = useState(false);    

    const handleStatutMenuClick = (e: string) => {
        props.setStatut(e);
        message.info('Vous avez selectionne le statut ' + e);
    };
    
    const handleCriticiteMenuClick = (e: string) => {
        props.setCriticite(e);
        message.info('Vous avez selectionne le niveau de criticite ' + e);
    }; 

    const handleVisibiliteMenuClick = (e: string) => {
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

                const LienNoteFiltre = new FiltrerLienNoteCommand();
                LienNoteFiltre.coucheMetierId = props.coucheMetierId;
                LienNoteFiltre.coucheMetier = props.coucheMetier;
                LienNoteFiltre.inclureSupprime = props.afficherSupprimes == undefined ? false : props.afficherSupprimes;
                filtrerLiensNotesFeature(LienNoteFiltre)
                    .then(() => {
                        props.setLiensNotes(noteStore.liensNotes);
                        props.setChangeNote(false);
                    })
            });
    };

    return (
        <ReturnDiv
            content={
                <Drawer
                    title={props.changeNote ? "Modifier note" : undefined}
                    placement="right"
                    onClose={handleChangeCancel}
                    open={props.changeNote}
                    closable={false}
                    width={"35%"}
                    footer={
                        <Flex justify="space-between">
                            <BoutonNeutre shape={BoutonShapeEnum.default} size={BoutonSizeEnum.large} content="Annuler" onClick={handleChangeCancel} />
                            <BoutonAction shape={BoutonShapeEnum.default} size={BoutonSizeEnum.large} content="Valider" onClick={handleChangeValidate} />
                        </Flex>
                    }
                >
                    <Form.Item>
                        <DropdownSelect
                            element={props.statut}
                            value={props.statut}
                            items={noteStatutItems.filter(item => item.label == NoteStatutEnum.Publie)}
                            onclick={handleStatutMenuClick}
                        />
                    </Form.Item>
                    <Form.Item>
                        <DropdownSelect
                            element={props.visibilite}
                            value={props.visibilite}
                            items={noteVisibiliteItems}
                            onclick={handleVisibiliteMenuClick}
                        />
                    </Form.Item>
                    <Form.Item>
                        <DropdownSelect
                            element={props.criticite}
                            value={props.criticite}
                            items={noteCriticiteItems}
                            onclick={handleCriticiteMenuClick}
                        />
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
                                <div style={{ textAlign: "start", backgroundColor: "lightGray", padding: "5%", border: "solid 0.5px gray" }}>
                                    <p>ApplicationId : {props.lienNote?.note?.id}</p>
                                    <p>ModuleId : {props.lienNote?.note?.moduleId}</p>
                                    <p>Date de creation : {props.lienNote?.creationDate.toString()}</p>
                                    <p>Date de derniere modification : {props.lienNote?.modificationDate.toString()}</p>
                                    <p>Date de suppression : {props.lienNote?.suppressionDate?.toString()}</p>
                                    <p>Creation user : {props.lienNote?.creationUserId}</p>
                                    <p>Suppression user : {props.lienNote?.suppressionUserId}</p>
                                    <p>Est supprime : {props.lienNote?.estSupprime}</p>
                                    <p>Suppression token : {props.lienNote?.suppressionToken}</p>
                                </div>
                            </Form.Item>
                            : <></>
                        }
                    </>
                </Drawer>
            }
        />
    );
});



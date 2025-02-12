/* eslint-disable react-refresh/only-export-components */
import { Drawer, Flex, Form, Input, message, Radio } from 'antd';
import { observer } from 'mobx-react-lite';
import { useState } from 'react';
import { LienNote } from '../../app/models/notes/LienNote';
import { CreerNoteCommand } from '../../app/models/notes/Note';
import { noteCriticiteItems } from '../../app/models/notes/NoteCriticiteEnum';
import { noteVisibiliteItems } from '../../app/models/notes/NoteVisibiliteEnum';
import { useStore } from '../../app/stores/Store';
import BoutonAction from '../composants/BoutonAction';
import DropdownSelect from '../composants/DropdownSelect';
import BoutonNeutre from '../composants/BoutonNeutre';
import ReturnDiv from '../composants/ReturnDiv';
import { BoutonShape, BoutonSize } from '../composants/BoutonEnum';

const { TextArea } = Input;

interface IMyProps {
    setLiensNotes: (arg0: LienNote[] | undefined) => void,
    coucheMetierId: string,
    coucheMetier: string,
    afficherSupprimes: boolean,
    creationNote: boolean, setCreationNote: (arg0: boolean) => void
}
export default observer(function CreerNote (props: IMyProps) {
    const { noteStore } = useStore();
    const { creerNoteFeature, filtrerNotesFeature } = noteStore;

    const [statut, setStatut] = useState("brouillon");
    const [visibilite, setVisibilite] = useState("Interne");
    const [criticite, setCriticite] = useState("Normal");
    const [commentaire, setCommentaire] = useState("");
    const [coucheMetier, setCoucheMetier] = useState(props.coucheMetier); // TODO : Passer par useParams? ou par les propriétés? ou par noteStore? 
    const [coucheMetierId, setCoucheMetierId] = useState(props.coucheMetierId);
    const [module, setModule] = useState("ModuleNotes");

    
    const handleCriticiteMenuClick = (e: string) => {
        setCriticite(e);
        message.info('Vous avez selectionne le niveau de criticite ' + e);
    };

    const handleVisibiliteMenuClick = (e: string) => {
        setVisibilite(e);
        message.info('Vous avez selectionne le niveau de visibilite ' + e);
    };
    
    const handleCommentaireChange = (event: React.ChangeEvent<HTMLTextAreaElement>) => {
        setCommentaire(event.currentTarget.value);
    }

    const creerNote = () => {
        const command = new CreerNoteCommand();
        command.statut = statut;
        command.visibilite = visibilite;
        command.criticite = criticite;
        command.commentaire = commentaire;
        command.publicationDate = null;
        command.coucheMetier = coucheMetier;
        command.coucheMetierId = coucheMetierId;
        command.module = module;

        creerNoteFeature(command)
            .then(() => {
                filtrerNotesFeature("coucheMetierId=" + props.coucheMetierId + "&coucheMetier=" + props.coucheMetier + "&InclureSupprime=" + props.afficherSupprimes)
                    .then(() => {
                        props.setLiensNotes(noteStore.liensNotes);
                    });

                handleCancel();
            });
    }

    const resetFormulaire = () => {
        setStatut("brouillon");
        setVisibilite("Interne");
        setCriticite("Normal");
        setCommentaire("");
    }

    const handleCancel = () => {
        props.setCreationNote(false);
        resetFormulaire();
    };

    return (
        <ReturnDiv
            content={
                <Drawer
                    title={props.creationNote ? "Creer note" : undefined}
                    placement="right"
                    onClose={handleCancel}
                    width={"35%"}
                    open={props.creationNote}
                    closable={false}
                    footer={
                        <Flex justify="space-between">
                            <BoutonNeutre shape={BoutonShape.default} size={BoutonSize.large} content="Annuler" onClick={handleCancel} />
                            <BoutonAction shape={BoutonShape.default} size={BoutonSize.large} content="Valider" onClick={creerNote} />
                        </Flex>
                    }
                >
                    <Form>
                        <Form.Item>
                            <Radio.Group value={statut} onChange={(e) => setStatut(e.target.value)}>
                                <Radio.Button value="brouillon">Brouillon</Radio.Button>
                                <Radio.Button value="publie">Publier</Radio.Button>
                            </Radio.Group>
                        </Form.Item>
                        <Form.Item>
                            <DropdownSelect
                                element={criticite}
                                value={criticite}
                                items={noteCriticiteItems}
                                onclick={handleCriticiteMenuClick}
                            />
                        </Form.Item>
                        <Form.Item>
                            <DropdownSelect
                                element={visibilite}
                                value={visibilite}
                                items={noteVisibiliteItems}
                                onclick={handleVisibiliteMenuClick}
                            />
                        </Form.Item>
                        <Form.Item>
                            <TextArea placeholder="Commentaire" showCount maxLength={200} rows={4} onChange={handleCommentaireChange} value={commentaire} />
                        </Form.Item>
                    </Form>
                </Drawer>
            }
        />
    );
});
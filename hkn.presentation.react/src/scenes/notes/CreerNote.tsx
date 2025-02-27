/* eslint-disable react-refresh/only-export-components */
import { Drawer, Flex, Form, Input, message, Radio } from 'antd';
import { observer } from 'mobx-react-lite';
import { useState } from 'react';
import BoutonAction from '../../composants/commun/BoutonAction';
import { BoutonShapeEnum, BoutonSizeEnum } from '../../composants/commun/BoutonEnum';
import BoutonNeutre from '../../composants/commun/BoutonNeutre';
import DropdownSelect from '../../composants/commun/DropdownSelect';
import ReturnDiv from '../../composants/commun/ReturnDiv';
import { LienNote, FiltrerLienNoteCommand } from '../../services/models/notes/LienNote';
import { LienNoteModuleEnum } from '../../services/models/notes/LienNoteModuleEnum';
import { CreerNoteCommand } from '../../services/models/notes/Note';
import { NoteCriticiteEnum, noteCriticiteItems } from '../../services/models/notes/NoteCriticiteEnum';
import { NoteStatutEnum } from '../../services/models/notes/NoteStatutEnum';
import { NoteVisibiliteEnum, noteVisibiliteItems } from '../../services/models/notes/NoteVisibiliteEnum';
import { useStore } from '../../services/stores/Store';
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
    const { creerNoteFeature, filtrerLiensNotesFeature } = noteStore;

    const [statut, setStatut] = useState(NoteStatutEnum.Brouillon);
    const [visibilite, setVisibilite] = useState(NoteVisibiliteEnum.Interne);
    const [criticite, setCriticite] = useState(NoteCriticiteEnum.Normal);
    const [commentaire, setCommentaire] = useState("");
    const [coucheMetier, setCoucheMetier] = useState(props.coucheMetier); // TODO : Passer par useParams? ou par les propriétés? ou par noteStore? 
    const [coucheMetierId, setCoucheMetierId] = useState(props.coucheMetierId);
    const [module, setModule] = useState(LienNoteModuleEnum.ModuleNotes);

    
    const handleCriticiteMenuClick = (e: NoteCriticiteEnum) => {
        setCriticite(e);
        message.info('Vous avez selectionne le niveau de criticite ' + e);
    };

    const handleVisibiliteMenuClick = (e: NoteVisibiliteEnum) => {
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
                const LienNoteFiltre = new FiltrerLienNoteCommand();
                LienNoteFiltre.coucheMetierId = props.coucheMetierId;
                LienNoteFiltre.coucheMetier = props.coucheMetier;
                LienNoteFiltre.inclureSupprime = props.afficherSupprimes;
                filtrerLiensNotesFeature(LienNoteFiltre)
                    .then(() => {
                        props.setLiensNotes(noteStore.liensNotes);
                    });

                handleCancel();
            });
    }

    const resetFormulaire = () => {
        setStatut(NoteStatutEnum.Brouillon);
        setVisibilite(NoteVisibiliteEnum.Interne);
        setCriticite(NoteCriticiteEnum.Normal);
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
                            <BoutonNeutre shape={BoutonShapeEnum.default} size={BoutonSizeEnum.large} content="Annuler" onClick={handleCancel} />
                            <BoutonAction shape={BoutonShapeEnum.default} size={BoutonSizeEnum.large} content="Valider" onClick={creerNote} />
                        </Flex>
                    }
                >
                    <Form>
                        <Form.Item>
                            <Radio.Group value={statut} onChange={(e) => setStatut(e.target.value)}>
                                <Radio.Button value={NoteStatutEnum.Brouillon}>Brouillon</Radio.Button>
                                <Radio.Button value={NoteStatutEnum.Publie}>Publier</Radio.Button>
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
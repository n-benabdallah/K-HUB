/* eslint-disable react-refresh/only-export-components */
import { Button, Grid, Icon, Segment } from "semantic-ui-react";
import { observer } from "mobx-react-lite";
import { Link } from "react-router-dom";
import { useState } from "react";
import { useStore } from "../../app/stores/Store";
import { CreerNoteCommand } from "../../app/models/notes/Note";

export default observer(function NoteCreate() {

    const { noteStore } = useStore();
    const { createNote } = noteStore;

    const [visibilite, setVisibilite] = useState("");
    const [criticite, setCriticite] = useState("");
    const [statut, setStatut] = useState("");
    const [commentaire, setCommentaire] = useState("");
    const [coucheMetier, setCoucheMetier] = useState("");
    const [coucheMetierId, setCoucheMetierId] = useState("");
    const [module, setModule] = useState("");

    function handleStatutChange(event: React.ChangeEvent<HTMLInputElement>) {
        setStatut(event.currentTarget.value);
    }
    function handleVisibiliteChange(event: React.ChangeEvent<HTMLInputElement>) {
        setVisibilite(event.currentTarget.value);
    }
    function handleCriticiteChange(event: React.ChangeEvent<HTMLInputElement>) {
        setCriticite(event.currentTarget.value);
    }
    function handleCommentaireChange(event: React.ChangeEvent<HTMLInputElement>) {
        setCommentaire(event.currentTarget.value);
    }
    function handleCoucheMetierChange(event: React.ChangeEvent<HTMLInputElement>) {
        setCoucheMetier(event.currentTarget.value);
    }
    function handleCoucheMetierIdChange(event: React.ChangeEvent<HTMLInputElement>) {
        setCoucheMetierId(event.currentTarget.value);
    }
    function handleModuleChange(event: React.ChangeEvent<HTMLInputElement>) {
        setModule(event.currentTarget.value);
    }

    return (
        <Grid>
            <Grid.Column width={10}>
                <Segment.Group>
                    <Segment attached='top'>
                        <Grid>
                            <Grid.Column width={1}>
                                <Icon size='large' color='teal' name='info' />
                            </Grid.Column>
                            <Grid.Column width={15}>
                                <b>Nouvelle note</b>
                                <br />
                            </Grid.Column>
                        </Grid>
                    </Segment>
                    <Segment attached>
                        <Grid verticalAlign='middle'>
                            <Grid.Column width={1}>
                                <Icon name='calendar' size='large' color='teal' />
                            </Grid.Column>
                            <Grid.Column width={15}>
                                <span>
                                    Statut : <input value={statut} onChange={handleStatutChange} />
                                    <br />
                                    Visibilite : <input value={visibilite} onChange={handleVisibiliteChange} />
                                    <br />
                                    Criticite : <input value={criticite} onChange={handleCriticiteChange} />
                                    <br />
                                    Commentaire : <input value={commentaire} onChange={handleCommentaireChange} />
                                    <br />
                                    Couche Metier : <input value={coucheMetier} onChange={handleCoucheMetierChange} />
                                    <br />
                                    Couche Metier Id : <input value={coucheMetierId} onChange={handleCoucheMetierIdChange} />
                                    <br />
                                    Module : <input value={module} onChange={handleModuleChange} />
                                    <br />
                                </span>
                                <span>
                                    <Button size="big" onClick={() => {
                                            const command = new CreerNoteCommand();
                                            command.statut = statut;
                                            command.visibilite = visibilite;
                                            command.criticite = criticite;
                                            command.commentaire = commentaire;
                                            command.publicationDate = null;
                                            command.coucheMetier = coucheMetier;
                                            command.coucheMetierId = coucheMetierId;
                                            command.module = module;

                                            createNote(command);
                                    }}>
                                        Creer
                                    </Button>
                                    <br />
                                    <br />
                                </span>
                            </Grid.Column>
                        </Grid>
                    </Segment>
                    <Segment attached>
                        <Grid verticalAlign='middle'>
                            <Grid.Column width={1}>
                                <Icon name='marker' size='large' color='teal' />
                            </Grid.Column>
                            <Grid.Column width={11}>
                                <span>
                                    <Button as={Link} to='/notes/' size="small">Retour a la liste </Button>
                                </span>
                                <br />
                                <span>
                                    <Button as={Link} to='/' size="small">Retour a la page d'accueil </Button>
                                </span>
                            </Grid.Column>
                        </Grid>
                    </Segment>
                </Segment.Group>
            </Grid.Column>
        </Grid>
    );
})
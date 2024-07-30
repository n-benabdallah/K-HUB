/* eslint-disable react-refresh/only-export-components */
import { Button, Grid, Icon, Segment } from "semantic-ui-react";
import { observer } from "mobx-react-lite";
import { Link, useParams } from "react-router-dom";
import { useState, useEffect } from "react";
import { useStore } from "../../app/stores/Store";
import { ModifierNoteCommand, Note } from "../../app/models/notes/Note";
import { NoteStatut } from "../../app/models/notes/NoteStatut";
import { NoteVisibilite } from "../../app/models/notes/NoteVisibilite";
import { NoteCriticite } from "../../app/models/notes/NoteCriticite";

export default observer(function NoteUpdate() {

    const { noteStore } = useStore();
    const { loadNote, updateNote } = noteStore;
    const { id } = useParams();

    useEffect(() => {
        if (id)
            loadNote(id)
                .then(() => {
                    console.log(noteStore.note);
                    setVisibilite(noteStore.note?.visibilite.toString());
                    setCriticite(noteStore.note?.criticite.toString());
                    setStatut(noteStore.note?.statut.toString());
                    setCommentaire(noteStore.note?.commentaire);

                })
        
    }, [id, loadNote])


    const [visibilite, setVisibilite] = useState(noteStore.note?.visibilite.toString());
    const [criticite, setCriticite] = useState(noteStore.note?.criticite.toString());
    const [statut, setStatut] = useState(noteStore.note?.statut.toString());
    const [commentaire, setCommentaire] = useState(noteStore.note?.commentaire);

    

    function handleStatutChange(event: React.ChangeEvent<HTMLSelectElement>) {
        setStatut(event.currentTarget.value);
    }
    function handleVisibiliteChange(event: React.ChangeEvent<HTMLSelectElement>) {
        setVisibilite(event.currentTarget.value);
    }
    function handleCriticiteChange(event: React.ChangeEvent<HTMLSelectElement>) {
        setCriticite(event.currentTarget.value);
    }
    function handleCommentaireChange(event: React.ChangeEvent<HTMLInputElement>) {
        setCommentaire(event.currentTarget.value);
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
                                    Statut : { statut } (non modifiable)
                                    <select className="form-control" id="statut" onChange={handleStatutChange} value={statut} hidden>
                                        <option value={"Brouillon"}>Brouillon</option>
                                        <option value={"Publie"}>Publie </option>
                                    </select>
                                    <br />
                                    Visibilite :
                                    <select className="form-control" id="visibilite" onChange={handleVisibiliteChange} value={visibilite}>
                                        <option value="Manager">Manager</option>
                                        <option value="Interne">Interne </option>
                                        <option value="Assureur">Assureur </option>
                                        <option value="Courtier">Courtier </option>
                                        <option value="Client">Client </option>
                                        <option value="General">General  </option>
                                    </select>
                                    <br />
                                    Criticite :
                                    <select className="form-control" id="criticite" onChange={handleCriticiteChange} value={criticite}>
                                        <option value="Normal">Normal</option>
                                        <option value="Alerte">Alerte </option>
                                        <option value="Important">Important </option>
                                        <option value="Critique">Critique  </option>
                                    </select>
                                    <br />
                                    Commentaire : <input value={commentaire} onChange={handleCommentaireChange} />
                                    <br />
                                </span>
                                <span>
                                    <Button size="big" onClick={() => {
                                        console.log("avant");
                                        console.log(noteStore.note);
                                        const updatedNote = new Note(noteStore.note);
                                        updatedNote.statut = NoteStatut[statut! as keyof typeof NoteStatut];
                                        updatedNote.visibilite = NoteVisibilite[visibilite! as keyof typeof NoteVisibilite]!;
                                        updatedNote.criticite = NoteCriticite[criticite! as keyof typeof NoteCriticite]!; 
                                        updatedNote.commentaire = commentaire!;
                                        
                                        const command = new ModifierNoteCommand();
                                        command.note = updatedNote;
                                        updateNote(command)
                                            .then(() => { console.log("apres"); console.log(noteStore.note) });

                                    }}>
                                        Modifier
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
                                    <Button as={Link} to='/notes/update/' size="small" onClick={() => console.log(noteStore)} >Retour a la liste </Button>
                                </span>
                                <br />
                                <span>
                                    <Button as={Link} to='/' size="small" onClick={() => console.log(noteStore)} >Retour a la page d'accueil </Button>
                                </span>
                            </Grid.Column>
                        </Grid>
                    </Segment>
                </Segment.Group>
            </Grid.Column>
        </Grid>
    );
})
/* eslint-disable react-refresh/only-export-components */
import { observer } from "mobx-react-lite";
import { useEffect, useState } from "react";
import { Button, Grid, Icon, Segment } from "semantic-ui-react";
import { useStore } from "../../app/stores/Store";
import { ModifierNoteCommand, Note } from "../../app/models/notes/Note";
import { NoteStatut } from "../../app/models/notes/NoteStatut";
import { NoteVisibilite } from "../../app/models/notes/NoteVisibilite";
import { NoteCriticite } from "../../app/models/notes/NoteCriticite";

interface IMyProps { idNote: string, isDeleted: boolean}

export default observer(function NoteFiche(props: IMyProps) {

    const { noteStore } = useStore();
    const { loadNote, updateNote, deleteNote, restoreNote, publishNote } = noteStore;
    const id = props.idNote;//useParams();
    const [isDeleted, setIsDeleted] = useState(props.isDeleted)
    const [localNote, setLocalNote] = useState(noteStore.note);

    const [changeNote, setChangeNote] = useState(false)
    const [visibilite, setVisibilite] = useState(noteStore.note?.visibilite.toString());
    const [criticite, setCriticite] = useState(noteStore.note?.criticite.toString());
    const [statut, setStatut] = useState(noteStore.note?.statut.toString());
    const [commentaire, setCommentaire] = useState(noteStore.note?.commentaire);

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
                })

    }, [id, loadNote])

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
            <Grid.Column width={10} style={isDeleted ? { color: "grey" } : { color: "black" }}>
                <Segment.Group>
                    <Segment attached='top'>
                        <Grid>
                            <Grid.Column width={1}>
                                <Icon size='large' color='teal' name='info' />
                            </Grid.Column>
                            <Grid.Column width={15}>
                                <b>
                                    {isDeleted ?
                                        <s>Note {localNote?.id}</s>
                                        : <>Note  {localNote?.id}</>
                                    }
                                </b>
                                <br />
                                Module id : {localNote?.moduleId}
                            </Grid.Column>
                        </Grid>
                    </Segment>
                    <Segment attached>
                        <Grid verticalAlign='middle'>
                            <Grid.Column width={1}>
                                <Icon name='calendar' size='large' color='teal' />
                            </Grid.Column>
                            <Grid.Column width={15}>
                                <span >
                                    <>
                                        Visibilite :{' '}
                                        <>
                                            {changeNote ?
                                                <select className="form-control" onChange={handleVisibiliteChange} value={visibilite}>
                                                    <option value="Manager">Manager</option>
                                                    <option value="Interne">Interne</option>
                                                    <option value="Assureur">Assureur</option>
                                                    <option value="Courtier">Courtier</option>
                                                    <option value="Client">Client</option>
                                                    <option value="General">General</option>
                                                </select>
                                                :
                                                localNote?.visibilite
                                            } 
                                        </>
                                    </>
                                    <br />
                                    <>
                                        Criticite :{' '}
                                        <>
                                            {changeNote ?
                                                <select className="form-control" onChange={handleCriticiteChange} value={criticite}>
                                                    <option value="Normal">Normal</option>
                                                    <option value="Alerte">Alerte</option>
                                                    <option value="Important">Important</option>
                                                    <option value="Critique">Critique</option>
                                                </select>
                                                :
                                                localNote?.criticite
                                            }
                                        </>
                                    </>
                                    <br />
                                    <>
                                        Statut : {localNote?.statut} {changeNote ? "(non modifiable)" : ""}
                                    </>
                                    <br />
                                    <>
                                        Date de publication : {localNote?.publicationDate} {changeNote ? "(non modifiable)" : ""}
                                    </>
                                    <br />
                                    <>
                                        Commentaire :{' '}
                                        <>
                                            {changeNote ?
                                                <input value={commentaire} onChange={handleCommentaireChange} />
                                                :
                                                localNote?.commentaire
                                            }
                                        </>
                                    </>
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
                                {/*<span>*/}
                                {/*    <Button as={Link} to='/notes/' size="small" onClick={() => console.log(noteStore)} >Retour a la liste </Button>*/}
                                {/*</span>*/}
                                {/*<br />*/}
                                {/*<span>*/}
                                {/*    <Button as={Link} to='/' size="small" onClick={() => console.log(noteStore)} >Retour a la page d'accueil </Button>*/}
                                {/*</span>*/}
                                <Button disabled={isDeleted} size="small" onClick={() => {
                                    deleteNote(localNote.id)
                                    .then(() => {
                                        setLocalNote(noteStore.note);
                                        setIsDeleted(true);
                                    })
                                }}>
                                    Supprimer
                                </Button>
                                <Button disabled={!isDeleted} size="small" onClick={() => {
                                    restoreNote(localNote.id)
                                    .then(() => {
                                        setLocalNote(noteStore.note);
                                        setIsDeleted(false);
                                    })
                                }}>
                                    Restaurer
                                </Button>
                                <Button disabled={localNote?.statut.toString() == "Publie" || isDeleted} size="small" onClick={() => {
                                    publishNote(localNote.id)
                                    .then(() => {
                                        setLocalNote(noteStore.note);
                                    })
                                }}>
                                    Publier
                                </Button>
                                <Button hidden={changeNote} disabled={isDeleted} className="modifier" size="small" onClick={() => {
                                    setChangeNote(true);
                                    //const collection = document.getElementsByClassName("modifier");
                                    //for (let i = 0; i < collection.length; i++) {
                                    //    collection[i].setAttribute("disabled", true);
                                    //}
                                }}>
                                    Modifier
                                </Button>
                                <Button hidden={!changeNote} disabled={isDeleted} size="small" onClick={() => {
                                    console.log("avant");
                                    console.log(noteStore.note);
                                    console.log(localNote);
                                    const updatedNote = new Note(localNote);
                                    updatedNote.statut = NoteStatut[statut! as keyof typeof NoteStatut];
                                    updatedNote.visibilite = NoteVisibilite[visibilite! as keyof typeof NoteVisibilite]!;
                                    updatedNote.criticite = NoteCriticite[criticite! as keyof typeof NoteCriticite]!;
                                    updatedNote.commentaire = commentaire!;

                                    const command = new ModifierNoteCommand();
                                    command.note = updatedNote;
                                    updateNote(command)
                                        .then(() => {
                                            console.log("apres");
                                            console.log(noteStore.note);
                                            console.log(localNote);
                                            setLocalNote(noteStore.note);
                                        });
                                    setChangeNote(false);
                                  
                                }}>
                                    Valider modification
                                </Button>
                            </Grid.Column>
                        </Grid>
                    </Segment>
                </Segment.Group>
            </Grid.Column>
        </Grid>
    );
})
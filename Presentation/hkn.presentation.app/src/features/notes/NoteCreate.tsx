/* eslint-disable react-refresh/only-export-components */
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { Button, Grid, Icon, Segment } from "semantic-ui-react";
import { LienNote } from '../../app/models/notes/LienNote';
import { CreerNoteCommand } from "../../app/models/notes/Note";
import { useStore } from "../../app/stores/Store";



interface IMyProps { functionMaj: (liens : LienNote[]) => void, }

export default observer(function NoteCreate(props: IMyProps) {

    const { noteStore } = useStore();
    const { createNote, listAllNotes } = noteStore;

    const [visibilite, setVisibilite] = useState("Manager");
    const [criticite, setCriticite] = useState("Normal");
    const [statut, setStatut] = useState("Brouillon");
    const [commentaire, setCommentaire] = useState("");
    const [coucheMetier, setCoucheMetier] = useState("Dossier");
    const [coucheMetierId, setCoucheMetierId] = useState("");
    const [module, setModule] = useState("ModuleNotes");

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
    function handleCoucheMetierChange(event: React.ChangeEvent<HTMLSelectElement>) {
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
                                    Statut : {" "}
                                    <select className="form-control" id="statut" onChange={handleStatutChange} value={statut}>
                                        <option value="Brouillon">Brouillon</option>
                                        <option value="Publie ">Publie </option>
                                    </select>
                                    {/*<input value={statut} onChange={handleStatutChange} />*/}
                                    <br />
                                    Visibilite : {" "}
                                    <select className="form-control" id="visibilite" onChange={handleVisibiliteChange} value={visibilite}>
                                        <option value="Manager">Manager</option>
                                        <option value="Interne ">Interne </option>
                                        <option value="Assureur ">Assureur </option>
                                        <option value="Courtier ">Courtier </option>
                                        <option value="Client ">Client </option>
                                        <option value="General  ">General  </option>
                                    </select>
                                    {/*<input value={visibilite} onChange={handleVisibiliteChange} />*/}
                                    <br />
                                    Criticite : {" "}
                                    <select className="form-control" id="criticite" onChange={handleCriticiteChange} value={criticite}>
                                        <option value="Normal">Normal</option>
                                        <option value="Alerte ">Alerte </option>
                                        <option value="Important ">Important </option>
                                        <option value="Critique  ">Critique  </option>
                                    </select>
                                    {/*<input value={criticite} onChange={handleCriticiteChange} />*/}
                                    <br />
                                    Commentaire : <input value={commentaire} onChange={handleCommentaireChange} />
                                    <br />
                                    Couche Metier : {" "}
                                    <select className="form-control" id="coucheMetier" onChange={handleCoucheMetierChange} value={coucheMetier}>
                                        <option value="Dossier">Dossier</option>
                                        <option value="Tache ">Tache </option>
                                    </select>
                                    {/*<input value={coucheMetier} onChange={handleCoucheMetierChange} />*/}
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

                                        createNote(command)
                                            .then(() => {
                                            listAllNotes(true)
                                            .then(() => {
                                                props.functionMaj(noteStore.liensNotes!);
                                            });

                                            setVisibilite("Manager");
                                            setCriticite("Normal");
                                            setStatut("Brouillon");
                                            setCommentaire("");
                                            setCoucheMetier("Dossier");
                                            setCoucheMetierId("");
                                            setModule("ModuleNotes");
                                        });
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
                            {/*<Grid.Column width={11}>*/}
                            {/*    <span>*/}
                            {/*        <Button as={Link} to='/notes/' size="small" onClick={ () => console.log(noteStore)} >Retour a la liste </Button>*/}
                            {/*    </span>*/}
                            {/*    <br />*/}
                            {/*    <span>*/}
                            {/*        <Button as={Link} to='/' size="small" onClick={() => console.log(noteStore)} >Retour a la page d'accueil </Button>*/}
                            {/*    </span>*/}
                            {/*</Grid.Column>*/}
                        </Grid>
                    </Segment>
                </Segment.Group>
            </Grid.Column>
        </Grid>
    );
})
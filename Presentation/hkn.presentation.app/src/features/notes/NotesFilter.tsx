/* eslint-disable react-refresh/only-export-components */
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { Button, Checkbox, Grid, Icon, Segment } from "semantic-ui-react";
import { useStore } from "../../app/stores/Store";
import { LienNote } from "../../app/models/notes/LienNote";

interface IMyProps { functionMaj: (liens: LienNote[]) => void, }

export default observer(function NotesFilter(props: IMyProps) {

    const { noteStore } = useStore();
    const { filterNotes } = noteStore;

    const [visibilite, setVisibilite] = useState("");
    const [criticite, setCriticite] = useState("");
    const [statut, setStatut] = useState("");
    const [commentaire, setCommentaire] = useState("");
    const [coucheMetier, setCoucheMetier] = useState("");
    const [coucheMetierId, setCoucheMetierId] = useState("");
    const [module, setModule] = useState("");
    const [inclureSupprime, setInclureSupprime] = useState(false);

    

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
    function handleInclureSupprimeChange(event: React.FormEvent<HTMLInputElement>) {
        setInclureSupprime(event.target.checked);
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
                                <b>Filtrer notes</b>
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
                                    Statut :{' '}
                                    <select className="form-control" id="statut" onChange={handleStatutChange} value={statut}>
                                        <option value={""}></option>
                                        <option value={"Brouillon"}>Brouillon</option>
                                        <option value={"Publie"}>Publie</option>
                                    </select>
                                    <br />
                                    Visibilite :{' '}
                                    <select className="form-control" id="visibilite" onChange={handleVisibiliteChange} value={visibilite}>
                                        <option value={""}></option>
                                        <option value="Manager">Manager</option>
                                        <option value="Interne">Interne</option>
                                        <option value="Assureur">Assureur</option>
                                        <option value="Courtier">Courtier</option>
                                        <option value="Client">Client</option>
                                        <option value="General">General</option>
                                    </select>
                                    <br />
                                    Criticite :{' '}
                                    <select className="form-control" id="criticite" onChange={handleCriticiteChange} value={criticite}>
                                        <option value={""}></option>
                                        <option value="Normal">Normal</option>
                                        <option value="Alerte">Alerte</option>
                                        <option value="Important">Important</option>
                                        <option value="Critique">Critique</option>
                                    </select>
                                    <br />
                                    Commentaire : <input value={commentaire} onChange={handleCommentaireChange} />
                                    <br />
                                    Couche Metier :{' '}
                                    <select className="form-control" id="coucheMetier" onChange={handleCoucheMetierChange} value={coucheMetier}>
                                        <option value={""}></option>
                                        <option value="Dossier">Dossier</option>
                                        <option value="Tache ">Tache </option>
                                    </select>
                                    <br />
                                    Couche Metier Id : <input value={coucheMetierId} onChange={handleCoucheMetierIdChange} />
                                    <br />
                                    Module : <input value={module} onChange={handleModuleChange} />
                                    <br />
                                    <Checkbox id="inclureSupprime" onChange={handleInclureSupprimeChange} label="Inclure supprimes" defaultChecked={inclureSupprime}> </Checkbox>
                                    <br />
                                </span>
                                <span>
                                    <Button size="big" onClick={() => {
                                        let filtre = "";
                                        if (coucheMetierId != '')
                                        {
                                            filtre = filtre + `coucheMetierId=${coucheMetierId}&`;
                                        }
                                            
                                        if (coucheMetier != '')
                                        {
                                            filtre = filtre + `coucheMetier=${coucheMetier}&`;
                                        }
                                            
                                        if (statut != '')
                                        {
                                            filtre = filtre + `Statut=${statut}&`;
                                        }
                                            
                                        if (criticite != '')
                                        {
                                            filtre = filtre + `Criticite=${criticite}&`;
                                        }
                                            
                                        if (visibilite != '')
                                        {
                                            filtre = filtre + `Visibilite=${visibilite}&`;
                                        }
                                            
                                        if (commentaire != '')
                                        {
                                            filtre = filtre + `Commentaire=${commentaire}&`;
                                        }
                                            
                                        filtre = filtre + `InclureSupprime=${inclureSupprime}`;
                                        
                                        filterNotes(filtre)
                                        .then(() => {
                                            console.log(filtre);
                                            console.log(noteStore.liensNotes);
                                            props.functionMaj(noteStore.liensNotes!);
                                        });                                        
                                    }}>
                                        Filtrer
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
                        </Grid>
                    </Segment>
                </Segment.Group>
            </Grid.Column>
        </Grid>
    );
})
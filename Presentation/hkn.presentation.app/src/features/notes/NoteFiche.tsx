/* eslint-disable react-refresh/only-export-components */
import { Button, Grid, Icon, Segment } from "semantic-ui-react";
import { observer } from "mobx-react-lite";
import { Link, useParams } from "react-router-dom";
import { useEffect } from "react";
import { useStore } from "../../app/stores/Store";

export default observer(function NoteFiche() {

    const { noteStore } = useStore();
    const { loadNote, note } = noteStore;
    const { id } = useParams();

    useEffect(() => {
        if (id) loadNote(id);
        console.log(note);

    }, [id, loadNote])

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
                                <b>Note {note?.id}</b>  
                                <br />
                                Module id : {note?.moduleId}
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
                                    Visibilite : {note?.visibilite}
                                    <br />
                                    Criticite : {note?.criticite}
                                    <br />
                                    Statut : {note?.statut}
                                    <br />
                                    Date de publication : {note?.publicationDate}
                                    <br />
                                    Commentaire : {note?.commentaire}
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
/* eslint-disable react-refresh/only-export-components */
import { Button, Grid, Icon, Segment } from "semantic-ui-react";
import { observer } from "mobx-react-lite";
import { Link, useParams } from "react-router-dom";
import { useEffect, useState } from "react";
import { useStore } from "../../app/stores/Store";

export default observer(function NoteFiche() {

    const { noteStore } = useStore();
    const { loadNote } = noteStore;
    const { id } = useParams();
    const [localNote, setLocalNote] = useState(noteStore.note);

    useEffect(() => {
        if (id)
            loadNote(id)
                .then(() => {
                    console.log(noteStore.note);
                    setLocalNote(noteStore.note);
                })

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
                                <b>Note {localNote?.id}</b>  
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
                                <span>
                                    Visibilite : {localNote?.visibilite}
                                    <br />
                                    Criticite : {localNote?.criticite}
                                    <br />
                                    Statut : {localNote?.statut}
                                    <br />
                                    Date de publication : {localNote?.publicationDate}
                                    <br />
                                    Commentaire : {localNote?.commentaire}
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
                                    <Button as={Link} to='/notes/' size="small" onClick={() => console.log(noteStore)} >Retour a la liste </Button>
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
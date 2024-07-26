/* eslint-disable react-refresh/only-export-components */
import { Button, Grid, Icon, Segment } from "semantic-ui-react";
import { observer } from "mobx-react-lite";
import { useEffect } from "react";
import { useStore } from "../../app/stores/Store";
import { Link } from "react-router-dom";
//import { format } from "date-fns";

export default observer(function NotesUpdateList() {

    const { noteStore } = useStore();
    const { listAllNotes, liensNotes } = noteStore;

    useEffect(() => {
        listAllNotes(false);
        console.log(liensNotes);

    }, [listAllNotes])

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
                                <p>Choisissez la note a mettre a jour : </p>
                            </Grid.Column>
                        </Grid>
                    </Segment>
                    <Segment>
                        <Grid verticalAlign='middle'>
                            <Grid.Column width={1}>
                                <Icon name='marker' size='large' color='teal' />
                            </Grid.Column>
                            <Grid.Column width={11}>    
                                <ul>
                                    { 
                                        liensNotes?.map((lienNote) => 
                                            <li> <Button as={Link} to={'/notes/update/' +lienNote.note.id} size="small">{lienNote.note.id}</Button> </li>
                                        )
                                    }
                                </ul>
                            </Grid.Column>
                        </Grid>
                    </Segment>
                </Segment.Group>
            </Grid.Column>
        </Grid>
    );
})
import { Grid, Icon, Segment } from "semantic-ui-react";
import { observer } from "mobx-react-lite";
import { useParams } from "react-router-dom";
import { useEffect } from "react";
import { useStore } from "../../app/stores/Store";
//import { format } from "date-fns";

export default observer(function NoteDetails() {

    const { NoteStore } = useStore();
    const { selectedNote: note, loadNote, clearSelectedNote } = NoteStore;
    const { id } = useParams();

    useEffect(() => {
        if (id) loadNote(id);

        return () => clearSelectedNote();

    }, [id, loadNote, clearSelectedNote])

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
                                <p>{note?.Commentaire}</p>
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
                                    {/*{format(note?.PublicationDate!, 'dd MMM yyyy h:mm aa')}*/}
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
                                <span>{note?.Visibilite}, {note?.Criticite}</span>
                            </Grid.Column>
                        </Grid>
                    </Segment>
                </Segment.Group>
            </Grid.Column>
        </Grid>
    );
})
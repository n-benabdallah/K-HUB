/* eslint-disable react-refresh/only-export-components */
import { Link } from "react-router-dom";
import { Container, Header, Segment, Image, Button, Divider } from "semantic-ui-react";
import { observer } from "mobx-react-lite";

export default observer(function HomePage() {

    return (
        <Segment inverted textAlign="center" vertical className="masthead">
            <Container text>
                <Header as='h1' inverted>
                    <Image size="massive" src='/assets/logo.png' alt='logo' style={{ marginBottom: 12 }} />
                    Reactivities
                </Header>
                <>
                    <Header as='h2' inverted content='Welcome to Reactivities' />
                    <Button as={Link} to='/notes/create' size="huge" inverted>
                        Create note
                    </Button>
                </>
                <>
                    <Divider horizontal inverted>Or</Divider>
                </>
                <>
                    <Button as={Link} to='/notes/' size="huge" inverted>
                        List notes
                    </Button>
                </>
                <>
                    <Divider horizontal inverted>Or</Divider>
                </>
                <>
                    <Button as={Link} to='/notes/update/' size="huge" inverted>
                        Update note
                    </Button>
                </>
                <>
                    <Divider horizontal inverted>Or</Divider>
                </>
                <>
                    <Button as={Link} to='/notes/filter/' size="huge" inverted>
                        Filter notes
                    </Button>
                </>
            </Container>
        </Segment>
    )
})
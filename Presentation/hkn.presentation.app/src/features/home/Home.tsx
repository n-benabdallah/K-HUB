/* eslint-disable react-refresh/only-export-components */
import { Link } from "react-router-dom";
import { Container, Header, Segment, Image, Button, Divider } from "semantic-ui-react";
import { observer } from "mobx-react-lite";
import Notes from "../notes/Notes";


interface IMyProps { selectedOption: string, }

export default observer(function HomePage(props: IMyProps) {

    return (
        <Segment inverted textAlign="center" vertical className="masthead">
            <Container text>
                <>
                    <Notes selectedOption={ props.selectedOption } />
                </>
            </Container>
        </Segment>
    )
})
/* eslint-disable react-refresh/only-export-components */
import { Card, Col, Flex } from "antd";
import { observer } from "mobx-react-lite";
import { AgenceEmail } from "../../app/models/courtiers/agences/AgenceEmail";
import { AgenceTelephone } from "../../app/models/courtiers/agences/AgenceTelephone";
import { colorsEnum } from "../../app/models/courtiers/common/GlobalTheme";
import ReturnDiv from "../../composants/commun/ReturnDiv";
import DetailAgenceEmails from "../../composants/courtiers/blocs-detail/DetailAgenceEmails";
import DetailAgenceTelephones from "../../composants/courtiers/blocs-detail/DetailAgenceTelephones";

interface IMyProps {
    agenceId: string,
    emails: AgenceEmail[], setEmails: (arg0: AgenceEmail[]) => void,
    telephones: AgenceTelephone[], setTelephones: (arg0: AgenceTelephone[]) => void
}

export default observer(function DetailAgenceCoordonnees(props: IMyProps) {

    return (
        <ReturnDiv
            content={
                <Flex>
                    <Col span={12}>
                        <Card style={{ marginRight: "1%", border: "1px solid", borderColor: colorsEnum.PrincipalBlue}}>
                            <DetailAgenceEmails agenceId={props.agenceId} emails={props.emails} setEmails={props.setEmails} />
                        </Card>
                    </Col>
                    <Col span={12} >
                        <Card style={{ marginLeft: "1%", border: "1px solid", borderColor: colorsEnum.PrincipalBlue}} >
                            <DetailAgenceTelephones agenceId={props.agenceId} telephones={props.telephones} setTelephones={props.setTelephones} />
                        </Card>
                    </Col>
                </Flex>
            }
        />
    );
});
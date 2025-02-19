/* eslint-disable react-refresh/only-export-components */
import { Card, Col, Flex } from "antd";
import { observer } from "mobx-react-lite";
import { AgenceEmail } from "../../app/models/courtiers/agences/AgenceEmail";
import { AgenceTelephone } from "../../app/models/courtiers/agences/AgenceTelephone";
import ReturnDiv from "../composants/ReturnDiv";
import DetailAgenceEmails from "./DetailAgenceEmails";
import DetailAgenceTelephones from "./DetailAgenceTelephones";
import { colorsEnum } from "../../app/models/courtiers/common/GlobalTheme";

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
                        <Card style={{ marginRight: "1%", border: "1px solid", borderColor: colorsEnum.PrincipalBlue, borderRadius: "0px" }}>
                            <DetailAgenceEmails agenceId={props.agenceId} emails={props.emails} setEmails={props.setEmails} />
                        </Card>
                    </Col>
                    <Col span={12} >
                        <Card style={{ marginLeft: "1%", border: "1px solid", borderColor: colorsEnum.PrincipalBlue, borderRadius: "0px" }} >
                            <DetailAgenceTelephones agenceId={props.agenceId} telephones={props.telephones} setTelephones={props.setTelephones} />
                        </Card>
                    </Col>
                </Flex>
            }
        />
    );
});
/* eslint-disable react-refresh/only-export-components */

import { Badge, Card, Col, Row } from "antd";
import { observer } from "mobx-react-lite";
import ReturnDiv from "../../../../composants/commun/ReturnDiv";
import DetailAgenceCoordonnees from "../../../../scenes/courtiers/blocs-detail/DetailAgenceCoordonnees";
import ResumeAgence from "../../../../scenes/courtiers/blocs-resume/ResumeAgence";
import { Agence } from "../../../../services/models/courtiers/agences/Agence";
import { AgenceEmail } from "../../../../services/models/courtiers/agences/AgenceEmail";
import { AgenceStatutEnum } from "../../../../services/models/courtiers/agences/AgenceStatutEnum";
import { AgenceTelephone } from "../../../../services/models/courtiers/agences/AgenceTelephone";
import { AgenceTypeEnum } from "../../../../services/models/courtiers/agences/AgenceTypeEnum";
import { colorsEnum } from "../../../../services/models/courtiers/common/GlobalTheme";

interface IMyProps {
    agenceId: string,
    localAgence: Agence | undefined, setLocalAgence: (arg0: Agence) => void,
    localEmails: AgenceEmail[], setLocalEmails: (arg0: AgenceEmail[]) => void,
    localTelephones: AgenceTelephone[], setLocalTelephones: (arg0: AgenceTelephone[]) => void,
    setActiveKey: (arg0: string) => void,
}

// TODO : implementer avec les routes
// Arborescence : pages/courtiers/{id} => recapCourtier

export default observer(function Courtiers(props: IMyProps) {
    return (
        <ReturnDiv
            content={
                <div>
                    <Row>
                        <Col span={24}>
                            <Badge.Ribbon text={props.localAgence?.statut} color={props.localAgence?.statut == AgenceStatutEnum.Suspendu ? "orange" : props.localAgence?.statut == AgenceStatutEnum.Radie ? "red" : "green"}>
                                <Badge.Ribbon text={props.localAgence?.type + (props.localAgence?.type == AgenceTypeEnum.Agent ? " de " + props.localAgence?.compagnie?.libelle : "")} color={colorsEnum.PrincipalBlue} style={{ transform: "translate(0px,40px)" }}>
                                    <Card hoverable={true} style={{ marginBottom: "1%", cursor: "default", border: "2px solid", borderColor: colorsEnum.PrincipalBlue }}>
                                        <ResumeAgence
                                            displayAgence={props.localAgence}
                                            setActiveKey={props.setActiveKey}
                                        />
                                    </Card>
                                </Badge.Ribbon>
                            </Badge.Ribbon>
                        </Col>
                    </Row>
                    <Row>
                        <Col span={24}>
                            <DetailAgenceCoordonnees
                                agenceId={props.localAgence == undefined ? "" : props.localAgence.id}
                                emails={props.localEmails} setEmails={props.setLocalEmails}
                                telephones={props.localTelephones} setTelephones={props.setLocalTelephones}
                            />
                        </Col>
                    </Row>
                </div>
            }
        />
    );
});
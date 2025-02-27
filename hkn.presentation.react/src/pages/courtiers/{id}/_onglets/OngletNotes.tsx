/* eslint-disable react-refresh/only-export-components */

import { Badge, Card, Col, Row } from "antd";
import { observer } from "mobx-react-lite";
import ResumeAgence from "../../../../scenes/courtiers/blocs-resume/ResumeAgence";
import Notes from "../../../../scenes/notes/Notes";
import { AgenceStatutEnum } from "../../../../services/models/courtiers/agences/AgenceStatutEnum";
import { AgenceTypeEnum } from "../../../../services/models/courtiers/agences/AgenceTypeEnum";
import { colorsEnum } from "../../../../services/models/courtiers/common/GlobalTheme";
import { LienNoteCoucheMetierEnum } from "../../../../services/models/notes/LienNoteCoucheMetierEnum";
import { Agence } from "../../../../services/models/courtiers/agences/Agence";

interface IMyProps {
    localAgence: Agence | undefined, setLocalAgence: (arg0: Agence | undefined) => void,
    setActiveKey: (arg0: string) => void,
}

// TODO : implementer avec les routes
// Arborescence : pages/courtiers/{id} => recapCourtier

export default observer(function OngletNotes(props: IMyProps) {
    return (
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
                    <Card style={{ border: "1px solid", borderColor: colorsEnum.PrincipalBlue, height: '100%' }}>
                        <Notes
                            coucheMetierId={props.localAgence == undefined ? "" : props.localAgence.id}
                            coucheMetier={LienNoteCoucheMetierEnum.Contrat}
                        />
                    </Card>
                </Col >
            </Row>
        </div>
    );
});
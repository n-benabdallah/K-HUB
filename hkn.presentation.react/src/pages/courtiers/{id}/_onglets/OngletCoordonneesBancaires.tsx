/* eslint-disable react-refresh/only-export-components */

import { Badge, Card, Col, Row } from "antd";
import { observer } from "mobx-react-lite";
import ReturnDiv from "../../../../composants/commun/ReturnDiv";
import DetailAgenceCoordonneesBancaires from "../../../../scenes/courtiers/blocs-detail/DetailAgenceCoordonneesBancaires";
import ResumeAgence from "../../../../scenes/courtiers/blocs-resume/ResumeAgence";
import { Agence } from "../../../../services/models/courtiers/agences/Agence";
import { AgenceCoordonneesBancaires } from "../../../../services/models/courtiers/agences/AgenceCoordonneesBancaires";
import { AgenceStatutEnum } from "../../../../services/models/courtiers/agences/AgenceStatutEnum";
import { AgenceTypeEnum } from "../../../../services/models/courtiers/agences/AgenceTypeEnum";
import { colorsEnum } from "../../../../services/models/courtiers/common/GlobalTheme";


interface IMyProps {
    agenceId: string,
    localAgence: Agence | undefined,
    localCoordonneesBancaires: AgenceCoordonneesBancaires[], setLocalCoordonneesBancaires: (arg0: AgenceCoordonneesBancaires[]) => void,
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
                            <Card style={{ border: "1px solid", borderColor: colorsEnum.PrincipalBlue }}>
                                <DetailAgenceCoordonneesBancaires
                                    agenceId={props.localAgence == undefined ? "" : props.localAgence.id}
                                    coordonneesBancaires={props.localCoordonneesBancaires} setCoordonneesBancaires={props.setLocalCoordonneesBancaires}
                                />
                            </Card>
                        </Col>
                    </Row>
                </div>
            }
        />
    );
});
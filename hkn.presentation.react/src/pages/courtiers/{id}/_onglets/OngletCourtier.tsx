/* eslint-disable react-refresh/only-export-components */

import { Badge, Card, Col, Row } from "antd";
import { observer } from "mobx-react-lite";
import ReturnDiv from "../../../../composants/commun/ReturnDiv";
import ResumeAgence from "../../../../scenes/courtiers/blocs-resume/ResumeAgence";
import ResumeAgenceCoordonnees from "../../../../scenes/courtiers/blocs-resume/ResumeAgenceCoordonnees";
import ResumeAgenceCoordonneesBancaires from "../../../../scenes/courtiers/blocs-resume/ResumeAgenceCoordonneesBancaires";
import ResumeInterlocuteurs from "../../../../scenes/courtiers/blocs-resume/ResumeInterlocuteurs";
import ResumeNotes from "../../../../scenes/notes/ResumeNotes";
import ResumeTaches from "../../../../scenes/taches/ResumeTaches";
import { Agence } from "../../../../services/models/courtiers/agences/Agence";
import { AgenceStatutEnum } from "../../../../services/models/courtiers/agences/AgenceStatutEnum";
import { AgenceTypeEnum } from "../../../../services/models/courtiers/agences/AgenceTypeEnum";
import { CoordonneesBancairesTypeEnum } from "../../../../services/models/courtiers/common/CoordonneesBancairesTypeEnum";
import { EmailFonctionEnum } from "../../../../services/models/courtiers/common/EmailFonctionEnum";
import { colorsEnum } from "../../../../services/models/courtiers/common/GlobalTheme";
import { TelephoneFonctionEnum } from "../../../../services/models/courtiers/common/TelephoneFonctionEnum";
import { Interlocuteur } from "../../../../services/models/courtiers/interlocuteurs/Interlocuteur";
import { LienNote } from "../../../../services/models/notes/LienNote";
import { LienTache } from "../../../../services/models/taches/LienTache";
import { AgenceEmail } from "../../../../services/models/courtiers/agences/AgenceEmail";
import { AgenceTelephone } from "../../../../services/models/courtiers/agences/AgenceTelephone";
import { AgenceCoordonneesBancaires } from "../../../../services/models/courtiers/agences/AgenceCoordonneesBancaires";

interface IMyProps {
    agenceId: string,
    localAgence: Agence | undefined,
    localInterlocuteurs: Interlocuteur[],
    representantLegal: Interlocuteur | undefined,
    localEmails: AgenceEmail[],
    localTelephones: AgenceTelephone[], 
    localCoordonneesBancaires: AgenceCoordonneesBancaires[],
    localLiensNotes: LienNote[] | undefined, setLocalLiensNotes: (arg0: LienNote[] | undefined) => void,
    localLiensTaches: LienTache[] | undefined, setLocalLiensTaches: (arg0: LienTache[] | undefined) => void,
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
                        <Col span={8}>
                            <Card hoverable={true} style={{ marginBottom: "1%", marginRight: "1%", cursor: "default", border: "2px solid", borderColor: colorsEnum.PrincipalBlue }}>
                                <ResumeInterlocuteurs
                                    interlocuteurs={props.localInterlocuteurs}
                                    representantLegal={props.representantLegal}
                                    setActiveKey={props.setActiveKey}
                                />
                            </Card>
                        </Col>
                        <Col span={8}>
                            <Card hoverable={true} style={{ marginBottom: "1%", marginLeft: "1%", marginRight: "1%", cursor: "default", border: "2px solid", borderColor: colorsEnum.PrincipalBlue }}>
                                <ResumeAgenceCoordonnees
                                    email={props.localEmails?.filter((e) => e.fonction == EmailFonctionEnum.Defaut)[0]}
                                    telephone={props.localTelephones?.filter((e) => e.fonction == TelephoneFonctionEnum.Defaut)[0]}
                                    setActiveKey={props.setActiveKey}
                                />
                            </Card>
                        </Col>
                        <Col span={8}>
                            <Card hoverable={true} style={{ marginBottom: "1%", marginLeft: "1%", height: "96%", cursor: "default", border: "2px solid", borderColor: colorsEnum.PrincipalBlue }}>
                                <ResumeAgenceCoordonneesBancaires
                                    coordonneesBancaires={props.localCoordonneesBancaires?.filter((e) => e.type == CoordonneesBancairesTypeEnum.Defaut)[0]}
                                    setActiveKey={props.setActiveKey}
                                />
                            </Card>
                        </Col>
                    </Row>
                    <Row>
                        <Col span={12}>
                            <Card hoverable={true} style={{ marginTop: "1%", marginRight: "1%", height: '100%', cursor: "default", border: "2px solid", borderColor: colorsEnum.PrincipalBlue }}>
                                <ResumeNotes
                                    liensNotes={props.localLiensNotes} setLiensNotes={props.setLocalLiensNotes}
                                    setActiveKey={props.setActiveKey}
                                    actionsDisabeled={true}
                                />
                            </Card>
                        </Col>
                        <Col span={12}>
                            <Card hoverable={true} style={{ marginTop: "1%", marginLeft: "1%", height: '100%', cursor: "default", border: "2px solid", borderColor: colorsEnum.PrincipalBlue }}>
                                <ResumeTaches
                                    liensTaches={props.localLiensTaches} setLiensTaches={props.setLocalLiensTaches}
                                    setActiveKey={props.setActiveKey}
                                    actionsDisabeled={true}
                                />
                            </Card>
                        </Col>
                    </Row>
                </div>
            }
        />
    );
});
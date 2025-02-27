/* eslint-disable react-refresh/only-export-components */

import { Badge, Card, Col, Row } from "antd";
import { observer } from "mobx-react-lite";
import { useEffect, useState } from "react";
import ReturnDiv from "../../../../composants/commun/ReturnDiv";
import ResumeAgence from "../../../../scenes/courtiers/blocs-resume/ResumeAgence";
import { AgenceEmail } from "../../../../services/models/courtiers/agences/AgenceEmail";
import { AgenceStatutEnum } from "../../../../services/models/courtiers/agences/AgenceStatutEnum";
import { AgenceTelephone } from "../../../../services/models/courtiers/agences/AgenceTelephone";
import { AgenceTypeEnum } from "../../../../services/models/courtiers/agences/AgenceTypeEnum";
import { colorsEnum } from "../../../../services/models/courtiers/common/GlobalTheme";
import { useStore } from "../../../../services/stores/Store";
import DetailAgenceCoordonnees from "../../../../scenes/courtiers/blocs-detail/DetailAgenceCoordonnees";

interface IMyProps {
    agenceId: string,
    setActiveKey: any,
    localAgence, setLocalAgence
}

// TODO : implementer avec les routes
// Arborescence : pages/courtiers/{id} => recapCourtier

export default observer(function Courtiers(props: IMyProps) {
    const { agenceEmailStore, agenceTelephoneStore } = useStore();
    const { listerAgenceEmailsFeature } = agenceEmailStore;
    const { listerAgenceTelephonesFeature } = agenceTelephoneStore;
    const [localEmails, setLocalEmails] = useState<AgenceEmail[]>([]);
    const [localTelephones, setLocalTelephones] = useState<AgenceTelephone[]>([]);


    useEffect(() => {
        listerAgenceEmailsFeature(props.agenceId)
            .then(() => {
                console.log(agenceEmailStore.AgencesEmails);
                const mails = agenceEmailStore.AgencesEmails?.filter((e:AgenceEmail ) => !e.estSupprime);
                setLocalEmails(mails != undefined ? mails : []);
            })

        listerAgenceTelephonesFeature(props.agenceId)
            .then(() => {
                console.log(agenceTelephoneStore.AgencesTelephones);
                const tels = agenceTelephoneStore.AgencesTelephones?.filter((e: AgenceTelephone) => !e.estSupprime);
                setLocalTelephones(tels != undefined ? tels : []);
            })

    }, [listerAgenceEmailsFeature, listerAgenceTelephonesFeature])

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
                                emails={localEmails} setEmails={setLocalEmails}
                                telephones={localTelephones} setTelephones={setLocalTelephones}
                            />
                        </Col>
                    </Row>
                </div>
            }
        />
    );
});
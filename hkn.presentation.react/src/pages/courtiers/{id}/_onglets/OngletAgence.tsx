/* eslint-disable react-refresh/only-export-components */

import { Badge, Card, Col, Row } from "antd";
import { observer } from "mobx-react-lite";
import { useEffect, useState } from "react";
import ReturnDiv from "../../../../composants/commun/ReturnDiv";
import DetailAgence from "../../../../scenes/courtiers/blocs-detail/DetailAgence";
import ResumeAgence from "../../../../scenes/courtiers/blocs-resume/ResumeAgence";
import { Agence } from "../../../../services/models/courtiers/agences/Agence";
import { AgenceCoordonneesPostales } from "../../../../services/models/courtiers/agences/AgenceCoordonneesPostales";
import { AgenceStatutEnum } from "../../../../services/models/courtiers/agences/AgenceStatutEnum";
import { AgenceTypeEnum } from "../../../../services/models/courtiers/agences/AgenceTypeEnum";
import { colorsEnum } from "../../../../services/models/courtiers/common/GlobalTheme";
import { useStore } from "../../../../services/stores/Store";
import { Interlocuteur } from "../../../../services/models/courtiers/interlocuteurs/Interlocuteur";

interface IMyProps {
    agenceId: string,
    localAgence: Agence | undefined, setLocalAgence: (arg0: Agence) => void,
    localInterlocuteurs: Interlocuteur[],
    representantLegal: Interlocuteur | undefined, setRepresentantLegal: (arg0: Interlocuteur | undefined) => void
    interlocuteursNoms: { label: string; value: string; }[],
    setActiveKey: (arg0: string) => void,
}

// TODO : implementer avec les routes
// Arborescence : pages/courtiers/{id} => recapCourtier

export default observer(function Courtiers(props: IMyProps) {
    const { agenceCoordonneesPostalesStore } = useStore();
    const { listerAgenceCoordonneesPostalesFeature } = agenceCoordonneesPostalesStore;
    const [localCoordonneesPostales, setLocalCoordonneesPostales] = useState<AgenceCoordonneesPostales[]>([]);


    useEffect(() => {
        listerAgenceCoordonneesPostalesFeature(props.agenceId)
            .then(() => {
                console.log(agenceCoordonneesPostalesStore.AgencesCoordonneesPostales);
                const coorPost = agenceCoordonneesPostalesStore.AgencesCoordonneesPostales?.filter(e => e.estActif && !e.estSupprime);
                setLocalCoordonneesPostales(coorPost != undefined ? coorPost : []);
            })
    }, [listerAgenceCoordonneesPostalesFeature])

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
                            <DetailAgence
                                agence={props.localAgence} setAgence={props.setLocalAgence}
                                coordonneesPostales={localCoordonneesPostales} setCoordonneesPostales={setLocalCoordonneesPostales}
                                representantLegal={props.representantLegal} setRepresentantLegal={props.setRepresentantLegal}
                                interlocuteurs={props.localInterlocuteurs}
                                interlocuteursNoms={props.interlocuteursNoms}
                            />
                        </Col>
                    </Row>
                </div>
            }
        />
    );
});

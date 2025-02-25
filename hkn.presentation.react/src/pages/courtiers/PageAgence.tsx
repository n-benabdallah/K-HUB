/* eslint-disable react-refresh/only-export-components */
import { Card, Col, Flex } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { Agence } from "../../app/models/courtiers/agences/Agence";
import { AgenceCoordonneesPostales } from "../../app/models/courtiers/agences/AgenceCoordonneesPostales";
import { AgenceEmail } from "../../app/models/courtiers/agences/AgenceEmail";
import { AgenceTelephone } from "../../app/models/courtiers/agences/AgenceTelephone";
import { CoordonneesBancairesTypeEnum } from "../../app/models/courtiers/common/CoordonneesBancairesTypeEnum";
import { colorsEnum } from "../../app/models/courtiers/common/GlobalTheme";
import { Interlocuteur } from "../../app/models/courtiers/interlocuteurs/Interlocuteur";
import ReturnDiv from "../../composants/commun/ReturnDiv";
import AgenceDatesCles from "../../composants/courtiers/blocs-detail/AgenceDatesCles";
import AgenceInfos from "../../composants/courtiers/blocs-detail/AgenceInfos";
import ModifierAgenceInfos from "../../composants/courtiers/blocs-modification/ModifierAgenceInfos";


interface IMyProps {
    agence: Agence | undefined, setAgence: (arg0: Agence) => void,
    coordonneesPostales: AgenceCoordonneesPostales[] | undefined, setCoordonneesPostales: (arg0: AgenceCoordonneesPostales[]) => void,
    representantLegal: Interlocuteur | undefined, setRepresentantLegal: (arg0: Interlocuteur | undefined) => void,
    interlocuteurs: Interlocuteur[], 
    interlocuteursNoms: { label: string; value: string; }[],
    email: AgenceEmail,
    telephone: AgenceTelephone
}

export default observer(function DetailAgence(props: IMyProps) {
    const [statut, setStatut] = useState(props.agence?.statut);
    const [raisonSociale, setRaisonSociale] = useState(props.agence?.raisonSociale);
    const [nomCommercial, setNomCommercial] = useState(props.agence?.nomCommercial);
    const [capitalSocial, setCapitalSocial] = useState(props.agence?.capitalSocial);
    const [rcs, setRcs] = useState(props.agence?.rcs);
    const [change, setChange] = useState(false);

    return (
        <ReturnDiv 
            content={
                <Flex>
                    <Col span={12}>
                        <Card style={{ marginRight: "1%", border: "1px solid", borderColor: colorsEnum.PrincipalBlue}}>
                            <div>
                                {change ?
                                    <ModifierAgenceInfos
                                        agenceId={props.agence?.id != undefined ? props.agence?.id : ""}
                                        agence={props.agence} setAgence={props.setAgence}
                                        statut={statut} setStatut={setStatut}
                                        raisonSociale={raisonSociale} setRaisonSociale={setRaisonSociale}
                                        nomCommercial={nomCommercial} setNomCommercial={setNomCommercial}
                                        capitalSocial={capitalSocial} setCapitalSocial={setCapitalSocial}
                                        rcs={rcs} setRcs={setRcs}
                                        interlocuteursNoms={props.interlocuteursNoms}
                                        representantLegal={props.representantLegal} setRepresentantLegal={props.setRepresentantLegal}
                                        coordonneesPostales={props.coordonneesPostales} setCoordonneesPostales={props.setCoordonneesPostales}
                                        change={change} setChange={setChange}
                                    />
                                    : undefined
                                }
                            </div>
                            <AgenceInfos
                                agence={props.agence}
                                coordonneesPostales={props.coordonneesPostales?.find(elem => elem.type == CoordonneesBancairesTypeEnum.Defaut)}
                                representantLegal={props.representantLegal}
                                email={props.email}
                                telephone={props.telephone}
                                setChange={setChange}
                            />
                        </Card>
                    </Col>
                    <Col span={12} >
                        <Card style={{ marginLeft: "1%", border: "1px solid", borderColor: colorsEnum.PrincipalBlue }}>
                            <AgenceDatesCles agence={props.agence} />
                        </Card>
                    </Col>
                </Flex>
            } 
        />
    );
});
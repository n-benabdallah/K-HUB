/* eslint-disable react-refresh/only-export-components */
import { Col, Row } from "antd";
import { useState } from "react";
import BoutonAction from "../../../composants/commun/BoutonAction";
import { BoutonSizeEnum, BoutonShapeEnum } from "../../../composants/commun/BoutonEnum";
import ReturnDiv from "../../../composants/commun/ReturnDiv";
import RIB from "../../../composants/courtiers/RIB";
import { AgenceCoordonneesBancaires } from "../../../services/models/courtiers/agences/AgenceCoordonneesBancaires";
import { CoordonneesBancairesTypeEnum } from "../../../services/models/courtiers/common/CoordonneesBancairesTypeEnum";
import { colorsEnum } from "../../../services/models/courtiers/common/GlobalTheme";
import ModifierAgenceCoordonneesBancaires from "../blocs-modification/ModifierAgenceCoordonneesBancaires";
import { observer } from "mobx-react-lite";
interface IMyProps {
    agenceId: string,
    coordonneesBancaires: AgenceCoordonneesBancaires[], setCoordonneesBancaires: (arg0: AgenceCoordonneesBancaires[]) => void
}

export default observer(function ResumeAgenceCoordonneesBancaires(props: IMyProps) {
    const [localCoordonnees, setLocalCoordonnees] = useState<AgenceCoordonneesBancaires>(props.coordonneesBancaires[0]);
    const [type, setType] = useState<CoordonneesBancairesTypeEnum | string>(CoordonneesBancairesTypeEnum.Defaut);
    const [titulaire, setTitulaire] = useState("");
    const [domiciliation, setDomiciliation] = useState("");
    const [iban, setIban] = useState("");
    const [bic, setBic] = useState("");
    const [changeCoordonnees, setChangeCoordonnees] = useState(false);
    const [ajoutCoordonnees, setAjoutCoordonnees] = useState(false);

    const handleAjoutClick = (type: string) => {
        setType(type);
        setIban("");
        setBic("");
        setTitulaire("");
        setDomiciliation("");
        setAjoutCoordonnees(true);
    };

    const handleChangeClick = (coordonnee: AgenceCoordonneesBancaires) => {
        setLocalCoordonnees(coordonnee);
        setType(coordonnee?.type);
        setIban(coordonnee?.iban);
        setBic(coordonnee?.bic);
        setTitulaire(coordonnee?.titulaire);
        setDomiciliation(coordonnee?.domiciliation);
        setChangeCoordonnees(true);
    };

    const handleCancel = () => {
        setAjoutCoordonnees(false);
        setChangeCoordonnees(false);
    };

    return (
        <ReturnDiv
            content={
                <div>
                    <ModifierAgenceCoordonneesBancaires
                        agenceId={props.agenceId}
                        coordonneesBancaires={localCoordonnees} setCoordonneesBancaires={props.setCoordonneesBancaires}
                        type={type} setType={setType}
                        iban={iban} setIban={setIban}
                        bic={bic} setBic={setBic}
                        titulaire={titulaire} setTitulaire={setTitulaire}
                        domiciliation={domiciliation} setDomiciliation={setDomiciliation}
                        ajout={ajoutCoordonnees} setAjout={setAjoutCoordonnees}
                        change={changeCoordonnees} setChange={setChangeCoordonnees}
                    />

                    <Row>
                        <Col span={12} style={{ paddingLeft: "2%" }}>
                            {props.coordonneesBancaires?.filter(e => e.type == CoordonneesBancairesTypeEnum.Defaut).length != 0 ?
                                <BoutonAction size={BoutonSizeEnum.default} shape={BoutonShapeEnum.default} content="Remplacer RIB" onClick={() => handleChangeClick(props.coordonneesBancaires?.filter(e => e.type == CoordonneesBancairesTypeEnum.Defaut)[0])} />
                                : <BoutonAction size={BoutonSizeEnum.default} shape={BoutonShapeEnum.default} content="Ajouter RIB" onClick={() => handleAjoutClick(CoordonneesBancairesTypeEnum.Defaut)} />
                            }
                        </Col>
                        <Col span={12} style={{ paddingLeft: "2%"}}>
                            {props.coordonneesBancaires?.filter(e => e.type == CoordonneesBancairesTypeEnum.Remboursement).length != 0 ?
                                <BoutonAction size={BoutonSizeEnum.default} shape={BoutonShapeEnum.default} content="Remplacer RIB de remboursement" onClick={() => handleChangeClick(props.coordonneesBancaires?.filter(e => e.type == CoordonneesBancairesTypeEnum.Remboursement)[0])} />
                                : <BoutonAction size={BoutonSizeEnum.default} shape={BoutonShapeEnum.default} content="Ajouter RIB de remboursement" onClick={() => handleAjoutClick(CoordonneesBancairesTypeEnum.Remboursement)} />
                            }
                        </Col>
                    </Row>

                    <Row>
                        <Col
                            span={12}
                            style={{ borderLeft: "solid 1px", borderColor: colorsEnum.PrincipalBlue, padding: "2%", alignContent: "end" }}
                        >
                            {props.coordonneesBancaires?.filter(e => e.type == CoordonneesBancairesTypeEnum.Defaut).length != 0 ?
                                <RIB
                                    agenceId={props.agenceId}
                                    coordonnees={props.coordonneesBancaires?.find(e => e.type == CoordonneesBancairesTypeEnum.Defaut)} setCoordonnees={props.setCoordonneesBancaires}
                                    handleCancel={handleCancel}
                                />
                                : undefined
                            }
                        </Col>

                        <Col
                            span={12}
                            style={{ borderLeft: "solid 1px", borderColor: colorsEnum.PrincipalBlue, padding: "2%", alignContent: "end" }}
                        >
                            {props.coordonneesBancaires?.filter(e => e.type == CoordonneesBancairesTypeEnum.Remboursement).length != 0 ?
                                <RIB
                                    agenceId={props.agenceId}
                                    coordonnees={props.coordonneesBancaires?.find(e => e.type == CoordonneesBancairesTypeEnum.Remboursement)} setCoordonnees={props.setCoordonneesBancaires}
                                    handleCancel={handleCancel}
                                />
                                : undefined
                            }
                        </Col>
                    </Row>
                </div>
            }
        />
    );
});
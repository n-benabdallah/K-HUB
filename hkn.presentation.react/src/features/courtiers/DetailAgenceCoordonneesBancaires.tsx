/* eslint-disable react-refresh/only-export-components */
import { DeleteOutlined } from "@ant-design/icons";
import { Col, Row, Space, Tag } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { AgenceCoordonneesBancaires, FiltrerAgenceCoordonneesBancairesCommand } from "../../app/models/courtiers/agences/AgenceCoordonneesBancaires";
import { CoordonneesBancairesTypeEnum } from "../../app/models/courtiers/common/CoordonneesBancairesTypeEnum";
import { colorsEnum } from "../../app/models/courtiers/common/GlobalTheme";
import { useStore } from "../../app/stores/Store";
import BoutonAction from "../composants/BoutonAction";
import { BoutonShape, BoutonSize } from "../composants/BoutonEnum";
import BoutonPopup from "../composants/BoutonPopup";
import InfoCopiable from "../composants/InfoCopiable";
import ReturnDiv from "../composants/ReturnDiv";
import ModifierAgenceCoordonneesBancaires from "./ModifierAgenceCoordonneesBancaires";

interface IMyProps {
    agenceId: string,
    coordonneesBancaires: AgenceCoordonneesBancaires[], setCoordonneesBancaires: (arg0: AgenceCoordonneesBancaires[]) => void
}

export default observer(function ResumeAgenceCoordonneesBancaires(props: IMyProps) {
    const { agenceCoordonneesBancairesStore } = useStore();
    const { filtrerAgenceCoordonneesBancairesFeature, supprimerAgenceCoordonneesBancairesFeature } = agenceCoordonneesBancairesStore;

    const [localCoordonnees, setLocalCoordonnees] = useState<AgenceCoordonneesBancaires>(props.coordonneesBancaires[0]);
    const [type, setType] = useState<CoordonneesBancairesTypeEnum | string>(CoordonneesBancairesTypeEnum.Defaut);
    const [titulaire, setTitulaire] = useState("");
    const [domiciliation, setDomiciliation] = useState("");
    const [iban, setIban] = useState("");
    const [bic, setBic] = useState("");
    const [changeCoordonnees, setChangeCoordonnees] = useState(false);
    const [ajoutCoordonnees, setAjoutCoordonnees] = useState(false);
    const [toDelete, setToDelete] = useState(false);
    const [boutonAction, setBoutonAction] = useState(false);
    const [boutonActionRemboursement, setBoutonActionRemboursement] = useState(false);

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
        setToDelete(false);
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
                                <BoutonAction size={BoutonSize.default} shape={BoutonShape.default} content="Remplacer RIB" onClick={() => handleChangeClick(props.coordonneesBancaires?.filter(e => e.type == CoordonneesBancairesTypeEnum.Defaut)[0])} />
                                : <BoutonAction size={BoutonSize.default} shape={BoutonShape.default} content="Ajouter RIB" onClick={() => handleAjoutClick(CoordonneesBancairesTypeEnum.Defaut)} />
                                }
                            </Col>
                            <Col span={12} style={{ paddingLeft: "2%"}}>
                            {props.coordonneesBancaires?.filter(e => e.type == CoordonneesBancairesTypeEnum.Remboursement).length != 0 ?
                                <BoutonAction size={BoutonSize.default} shape={BoutonShape.default} content="Remplacer RIB de remboursement" onClick={() => handleChangeClick(props.coordonneesBancaires?.filter(e => e.type == CoordonneesBancairesTypeEnum.Remboursement)[0])} />
                                : <BoutonAction size={BoutonSize.default} shape={BoutonShape.default} content="Ajouter RIB de remboursement" onClick={() => handleAjoutClick(CoordonneesBancairesTypeEnum.Remboursement)} />
                                }
                            </Col>
                        </Row>

                        <Row>
                        <Col
                            span={12}
                            style={{ borderLeft: "solid 1px", borderColor: colorsEnum.Primary, padding: "2%", alignContent: "end", minWidth: "300px" }}
                            onMouseOver={() => setBoutonAction(true)} onMouseOut={() => setBoutonAction(false)}
                        >
                                {props.coordonneesBancaires?.filter(e => e.type == CoordonneesBancairesTypeEnum.Defaut).length != 0 ?
                                    <>
                                        <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'space-between' }}>
                                            <div></div>
                                            {boutonAction ?
                                                <BoutonPopup
                                                    texte="Supprimer le RIB ?"
                                                    shape={BoutonShape.circle}
                                                    size={BoutonSize.default}
                                                    content={<DeleteOutlined />}
                                                    disabled={true}
                                                    onClick={() =>
                                                        supprimerAgenceCoordonneesBancairesFeature(props.agenceId, props.coordonneesBancaires?.filter(e => e.type == CoordonneesBancairesTypeEnum.Defaut)[0].id)
                                                            .then(() => {
                                                                const coordonneesFiltre = new FiltrerAgenceCoordonneesBancairesCommand();
                                                                coordonneesFiltre.agenceId = props.agenceId;
                                                                coordonneesFiltre.inclureNonActif = false;
                                                                filtrerAgenceCoordonneesBancairesFeature(props.agenceId, coordonneesFiltre)
                                                                    .then(() => {
                                                                        const coorBanc = agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires;
                                                                        props.setCoordonneesBancaires(coorBanc == undefined ? [] : coorBanc);
                                                                        handleCancel();
                                                                    })
                                                            })
                                                    }
                                                />
                                                : undefined
                                            }
                                        </Space>
                                        <p>{props.coordonneesBancaires?.find(e => e.type == CoordonneesBancairesTypeEnum.Defaut)?.titulaire}</p>
                                        <p><b><InfoCopiable info={props.coordonneesBancaires?.find(e => e.type == CoordonneesBancairesTypeEnum.Defaut)?.iban.match(/.{1,4}/g)?.join(' ')} /></b></p>
                                        <p><InfoCopiable info={props.coordonneesBancaires?.find(e => e.type == CoordonneesBancairesTypeEnum.Defaut)?.bic} /></p>
                                        <p style={{ fontSize: "80%" }}>{props.coordonneesBancaires?.find(e => e.type == CoordonneesBancairesTypeEnum.Defaut)?.domiciliation}</p>
                                    </>
                                    : undefined
                                }
                            </Col>

                            <Col
                                span={12}
                                style={{ borderLeft: "solid 1px", borderColor: colorsEnum.Primary, padding: "2%", alignContent: "end", minWidth: "300px" }}
                                onMouseOver={() => setBoutonActionRemboursement(true)} onMouseOut={() => setBoutonActionRemboursement(false)}
                            >
                                {props.coordonneesBancaires?.filter(e => e.type == CoordonneesBancairesTypeEnum.Remboursement).length != 0 ?
                                    <>
                                        <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'space-between' }}>
                                            <Tag style={{ margin: "9%" }}>Remboursement</Tag>
                                            {boutonActionRemboursement ?
                                                <BoutonPopup
                                                    texte="Supprimer le RIB de remboursement ?"
                                                    shape={BoutonShape.circle}
                                                    size={BoutonSize.default}
                                                    content={<DeleteOutlined />}
                                                    disabled={false}
                                                    onClick={() =>
                                                        supprimerAgenceCoordonneesBancairesFeature(props.agenceId, props.coordonneesBancaires?.filter(e => e.type == CoordonneesBancairesTypeEnum.Remboursement)[0].id)
                                                            .then(() => {
                                                                const coordonneesFiltre = new FiltrerAgenceCoordonneesBancairesCommand();
                                                                coordonneesFiltre.agenceId = props.agenceId;
                                                                coordonneesFiltre.inclureNonActif = false;
                                                                filtrerAgenceCoordonneesBancairesFeature(props.agenceId, coordonneesFiltre)
                                                                    .then(() => {
                                                                        const coorBanc = agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires;
                                                                        props.setCoordonneesBancaires(coorBanc == undefined ? [] : coorBanc);
                                                                        handleCancel();
                                                                    })
                                                            })
                                                    }
                                                />
                                                : undefined
                                            }
                                        </Space>
                                        <p>{props.coordonneesBancaires?.find(e => e.type == CoordonneesBancairesTypeEnum.Remboursement)?.titulaire}</p>
                                        <p><b><InfoCopiable info={props.coordonneesBancaires?.find(e => e.type == CoordonneesBancairesTypeEnum.Remboursement)?.iban.match(/.{1,4}/g)?.join(' ')} /></b></p>
                                        <p><InfoCopiable info={props.coordonneesBancaires?.find(e => e.type == CoordonneesBancairesTypeEnum.Remboursement)?.bic} /></p>
                                        <p style={{ fontSize: "80%" }}>{props.coordonneesBancaires?.find(e => e.type == CoordonneesBancairesTypeEnum.Remboursement)?.domiciliation}</p>
                                    </>
                                    : undefined
                                }
                            </Col>
                        </Row>
                </div>
            }
        />
    );
});
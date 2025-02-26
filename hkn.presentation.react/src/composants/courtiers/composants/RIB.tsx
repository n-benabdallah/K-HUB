import { DeleteOutlined } from "@ant-design/icons";
import { Tag } from "antd";
import Space from "antd/es/space";
import { useState } from "react";
import { FiltrerAgenceCoordonneesBancairesCommand } from "../../../services/models/courtiers/agences/AgenceCoordonneesBancaires";
import { CoordonneesBancairesTypeEnum } from "../../../services/models/courtiers/common/CoordonneesBancairesTypeEnum";
import { useStore } from "../../../services/stores/Store";
import { BoutonShapeEnum, BoutonSizeEnum } from "../../commun/BoutonEnum";
import BoutonPopup from "../../commun/BoutonPopup";
import InfoCopiable from "../../commun/InfoCopiable";

export default function RIB({ agenceId, coordonnees, setCoordonnees, handleCancel }) {

    const { agenceCoordonneesBancairesStore } = useStore();
    const { filtrerAgenceCoordonneesBancairesFeature, supprimerAgenceCoordonneesBancairesFeature } = agenceCoordonneesBancairesStore;
    const [boutonAction, setBoutonAction] = useState(false);

    return (
        <div onMouseOver={() => setBoutonAction(true)} onMouseOut={() => setBoutonAction(false)}>
            <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'space-between' }}>
                {coordonnees?.type == CoordonneesBancairesTypeEnum.Remboursement ?
                    <Tag style={{ margin: "9%" }}>Remboursement</Tag>
                    : <div><br/><br/></div>
                }
                {boutonAction ?
                    <BoutonPopup
                        texte="Supprimer le RIB ?"
                        shape={BoutonShapeEnum.circle}
                        size={BoutonSizeEnum.default}
                        content={<DeleteOutlined />}
                        disabled={coordonnees?.type == CoordonneesBancairesTypeEnum.Defaut}
                        onClick={() =>
                            supprimerAgenceCoordonneesBancairesFeature(agenceId, coordonnees?.id)
                                .then(() => {
                                    const coordonneesFiltre = new FiltrerAgenceCoordonneesBancairesCommand();
                                    coordonneesFiltre.agenceId = agenceId;
                                    coordonneesFiltre.inclureNonActif = false;
                                    filtrerAgenceCoordonneesBancairesFeature(agenceId, coordonneesFiltre)
                                        .then(() => {
                                            const coorBanc = agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires;
                                            setCoordonnees(coorBanc == undefined ? [] : coorBanc);
                                            handleCancel();
                                        })
                                })
                        }
                    />
                    : undefined
                }
            </Space>
            <p>{coordonnees?.titulaire}</p>
            <p><b><InfoCopiable info={coordonnees?.iban.match(/.{1,4}/g)?.join(' ')} /></b></p>
            <p><InfoCopiable info={coordonnees?.bic} /></p>
            <p style={{ fontSize: "80%" }}>{coordonnees?.domiciliation}</p>
        </div>
    );
}
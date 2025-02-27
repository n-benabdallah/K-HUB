/* eslint-disable react-refresh/only-export-components */
import { Checkbox, CheckboxProps, Divider, Drawer, Flex, Form, Input, message } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import BoutonAction from "../../../composants/commun/BoutonAction";
import { BoutonShapeEnum, BoutonSizeEnum } from "../../../composants/commun/BoutonEnum";
import BoutonNeutre from "../../../composants/commun/BoutonNeutre";
import BoutonPopup from "../../../composants/commun/BoutonPopup";
import DropdownSelect from "../../../composants/commun/DropdownSelect";
import ReturnDiv from "../../../composants/commun/ReturnDiv";
import { AgenceCoordonneesBancaires, AjouterAgenceCoordonneesBancairesCommand, FiltrerAgenceCoordonneesBancairesCommand } from "../../../services/models/courtiers/agences/AgenceCoordonneesBancaires";
import { CoordonneesBancairesTypeEnum, coordonneesBancairesTypeItems } from "../../../services/models/courtiers/common/CoordonneesBancairesTypeEnum";
import { useStore } from "../../../services/stores/Store";


interface IMyProps {
    agenceId: string,
    coordonneesBancaires: AgenceCoordonneesBancaires, setCoordonneesBancaires: (arg0: AgenceCoordonneesBancaires[]) => void, 
    type: CoordonneesBancairesTypeEnum | string, setType: (arg0: CoordonneesBancairesTypeEnum | string) => void,
    iban: string, setIban: (arg0: string) => void,
    bic: string, setBic: (arg0: string) => void,
    titulaire: string, setTitulaire: (arg0: string) => void,
    domiciliation: string, setDomiciliation: (arg0: string) => void,
    ajout: boolean, setAjout: (arg0: boolean) => void,
    change: boolean, setChange: (arg0: boolean) => void
}

export default observer(function ModifierAgenceCoordonneesBancaires(props: IMyProps) {
    const { agenceCoordonneesBancairesStore } = useStore();
    const { ajouterAgenceCoordonneesBancairesFeature, filtrerAgenceCoordonneesBancairesFeature, desactiverAgenceCoordonneesBancairesFeature } = agenceCoordonneesBancairesStore;

    const [remboursement, setRemboursement] = useState(false);

    const handleTypeMenuClick = (e: string) => {
        props.setType(e);
        message.info('Vous avez selectionne le type ' + e);
    };

    const handleIbanChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setIban(event.currentTarget.value);
    }

    const handleBicChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setBic(event.currentTarget.value);
    }

    const handleTitulaireChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setTitulaire(event.currentTarget.value);
    }

    const handleDomiciliationChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setDomiciliation(event.currentTarget.value);
    }

    const handleCheckboxChange: CheckboxProps['onChange'] = (e) => {
        console.log(`checked = ${e.target.checked}`);
        setRemboursement(e.target.checked);
    };

    const ajouteCoordonnees = (copieRemb: boolean) => {
        const command = new AjouterAgenceCoordonneesBancairesCommand();
        command.agenceId = props.agenceId;
        command.type = copieRemb ? CoordonneesBancairesTypeEnum.Remboursement : props.type;
        command.iban = props.iban;
        command.bic = props.bic;
        command.titulaire = props.titulaire;
        command.domiciliation = props.domiciliation;

        ajouterAgenceCoordonneesBancairesFeature(props.agenceId, command)
            .then(() => {
                message.info('AgenceCoordonneesBancaires ajoutee');

                const coordonneesFiltre = new FiltrerAgenceCoordonneesBancairesCommand();
                coordonneesFiltre.agenceId = props.agenceId;
                coordonneesFiltre.inclureNonActif = false;
                filtrerAgenceCoordonneesBancairesFeature(props.agenceId, coordonneesFiltre)
                    .then(() => {
                        const coorBanc = agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires;
                        props.setCoordonneesBancaires(coorBanc == undefined ? [] : coorBanc);
                        handleCancel();
                    })
            });
    }

    const changeCoordonnees = (id: string, copieRemb: boolean) => {
        desactiverAgenceCoordonneesBancairesFeature(props.agenceId, id)
            .then(() => {
                message.info('AgenceCoordonneesBancaires desactivee');
                const command = new AjouterAgenceCoordonneesBancairesCommand();
                command.agenceId = props.agenceId;
                command.type = copieRemb ? CoordonneesBancairesTypeEnum.Remboursement : props.type;
                command.iban = props.iban;
                command.bic = props.bic;
                command.titulaire = props.titulaire;
                command.domiciliation = props.domiciliation;

                ajouterAgenceCoordonneesBancairesFeature(props.agenceId, command)
                    .then(() => {
                        message.info('AgenceCoordonneesBancaires ajoutee');

                        const coordonneesFiltre = new FiltrerAgenceCoordonneesBancairesCommand();
                        coordonneesFiltre.agenceId = props.agenceId;
                        coordonneesFiltre.inclureNonActif = false;
                        filtrerAgenceCoordonneesBancairesFeature(props.agenceId, coordonneesFiltre)
                            .then(() => {
                                const coorBanc = agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires;
                                props.setCoordonneesBancaires(coorBanc == undefined ? [] : coorBanc);
                                handleCancel();
                            })
                    });
            });
    }

    const handleChangeValidate = () => {                
        if (props.change) {
            changeCoordonnees(props.coordonneesBancaires.id, false);
        }
        else if (props.ajout) {
            ajouteCoordonnees(false);
        }

        if (remboursement) {
            const coordonneesFiltre = new FiltrerAgenceCoordonneesBancairesCommand();
            coordonneesFiltre.agenceId = props.agenceId;
            coordonneesFiltre.type = CoordonneesBancairesTypeEnum.Remboursement;
            coordonneesFiltre.inclureNonActif = false;
            filtrerAgenceCoordonneesBancairesFeature(props.agenceId, coordonneesFiltre)
                .then(() => {
                    const coorBanc = agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires;
                    if (coorBanc != undefined && coorBanc.length > 0) {
                        changeCoordonnees(coorBanc[0].id, true);
                    }
                    else {
                        ajouteCoordonnees(true);
                    }
                })
        }
    };

    const handleDesactivateValidate = () => {
        desactiverAgenceCoordonneesBancairesFeature(props.agenceId, props.coordonneesBancaires.id)
            .then(() => {
                message.info('AgenceCoordonneesBancaires desactivee');
                const coordonneesFiltre = new FiltrerAgenceCoordonneesBancairesCommand();
                coordonneesFiltre.agenceId = props.agenceId;
                coordonneesFiltre.inclureNonActif = false;
                filtrerAgenceCoordonneesBancairesFeature(props.agenceId, coordonneesFiltre)
                    .then(() => {
                        const coorBanc = agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires;
                        props.setCoordonneesBancaires(coorBanc == undefined ? [] : coorBanc);
                        props.setChange(false);
                    })
        });
    }

    const handleCancel = () => {
        setRemboursement(false);
        props.setChange(false);
        props.setAjout(false);
    };

    return (
        <ReturnDiv
            content={
                <Drawer
                    title={props.ajout ? "Ajouter RIB" : props.change ? "Modifier RIB" : undefined}
                    width={"35%"}
                    placement="right"
                    onClose={handleCancel}
                    open={props.ajout || props.change}
                    closable={false}
                    footer={
                        <Flex justify="space-between">
                            <BoutonNeutre shape={BoutonShapeEnum.default} size={BoutonSizeEnum.large} content="Annuler" onClick={handleCancel} />
                            <BoutonAction shape={BoutonShapeEnum.default} size={BoutonSizeEnum.large} content="Valider" onClick={handleChangeValidate} />
                        </Flex>
                    }
                >
                    <Form>
                        {props.change ?
                            <>
                                <BoutonPopup
                                    texte="Desactiver la coordonnee bancaire ?"
                                    shape={BoutonShapeEnum.default}
                                    size={BoutonSizeEnum.large}
                                    content="Desactiver"
                                    onClick={handleDesactivateValidate}
                                />
                                <Divider />
                                <p style={{ color: "red" }}>Attention : le RIB actuel sera supprime</p>
                            </>
                            : undefined
                        }
                        <Form.Item>
                            <DropdownSelect
                                element={props.type}
                                value={props.type}
                                items={coordonneesBancairesTypeItems}
                                onclick={handleTypeMenuClick}
                                disabled={true}
                            />
                        </Form.Item>
                        <Form.Item>
                            <Input placeholder="Iban" showCount maxLength={27} onChange={handleIbanChange} value={props.iban} />
                        </Form.Item>
                        <Form.Item>
                            <Input placeholder="Bic" showCount maxLength={8} onChange={handleBicChange} value={props.bic} />
                        </Form.Item>
                        <Form.Item>
                            <Input placeholder="Titulaire" showCount maxLength={50} onChange={handleTitulaireChange} value={props.titulaire} />
                        </Form.Item>
                        <Form.Item>
                            <Input placeholder="Domiciliation" showCount maxLength={200} onChange={handleDomiciliationChange} value={props.domiciliation} />
                        </Form.Item>
                        {props.type == CoordonneesBancairesTypeEnum.Defaut ?
                            <Form.Item>
                                <Checkbox onChange={handleCheckboxChange} checked={remboursement}>Definir comme RIB de remboursement egalement</Checkbox>
                                {remboursement ?
                                    <div style={{ color: "red" }}>Attention : le RIB de remboursement actuel sera remplace</div>
                                    : undefined
                                }
                            </Form.Item>
                            : undefined
                        }

                    </Form>
                </Drawer>
            }
        />
    );
});

/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, CloseOutlined } from "@ant-design/icons";
import { Button, Divider, Drawer, Flex, Form, Input, message, Popconfirm, Space } from "antd";
import { observer } from "mobx-react-lite";
import { SetStateAction } from "react";
import { AgenceCoordonneesBancaires, AjouterAgenceCoordonneesBancairesCommand, ModifierAgenceCoordonneesBancairesCommand } from "../../app/models/courtiers/agences/AgenceCoordonneesBancaires";
import { coordonneesBancairesTypeItems } from "../../app/models/courtiers/common/CoordonneesBancairesType";
import { useStore } from "../../app/stores/Store";
import DropdownSelect from "../composants/DropdownSelect";


interface IMyProps {
    majRender: (coordonnees: AgenceCoordonneesBancaires[]) => void, agenceId: string, ajout: boolean, setAjout, change: boolean, setChange, coordonneesBancaires: AgenceCoordonneesBancaires
    type, setType, iban, setIban, bic, setBic, titulaire, setTitulaire, domiciliation, setDomiciliation
}
export default observer(function AjouterAgenceCoordonneesBancaires(props: IMyProps) {
    const { agenceCoordonneesBancairesStore } = useStore();
    const { ajouterAgenceCoordonneesBancairesFeature, filtrerAgenceCoordonneesBancairesFeature, modifierAgenceCoordonneesBancairesFeature, desactiverAgenceCoordonneesBancairesFeature } = agenceCoordonneesBancairesStore;

    const handleTypeMenuClick = (e: { key: SetStateAction<string>; }) => {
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

    const handleCancel = () => {
        props.setChange(false);
        props.setAjout(false);
    };

    const handleChangeValidate = () => {        
        
        if (props.change) {
            const newCoordonnees = new AgenceCoordonneesBancaires(props.coordonneesBancaires);
            newCoordonnees.iban = props.iban;
            newCoordonnees.bic = props.bic;
            newCoordonnees.titulaire = props.titulaire;
            newCoordonnees.domiciliation = props.domiciliation;

            const command = new ModifierAgenceCoordonneesBancairesCommand();
            command.coordonneesBancaires = newCoordonnees;
            modifierAgenceCoordonneesBancairesFeature(props.agenceId, command)
            .then(() => {
                message.info('AgenceCoordonneesBancaires mise a jour');
                filtrerAgenceCoordonneesBancairesFeature(props.agenceId, "agenceId=" + props.agenceId + "&InclureNonActif=false")
                .then(() => {
                    props.majRender(agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires!);
                    props.setChange(false);
                })
            });
        }
        if (props.ajout) {
            const command = new AjouterAgenceCoordonneesBancairesCommand();
            command.agenceId = props.agenceId;
            command.type = props.type;
            command.iban = props.iban;
            command.bic = props.bic;
            command.titulaire = props.titulaire;
            command.domiciliation = props.domiciliation;

            ajouterAgenceCoordonneesBancairesFeature(props.agenceId, command)
            .then(() => {
                message.info('AgenceCoordonneesBancaires ajoutee');
                filtrerAgenceCoordonneesBancairesFeature(props.agenceId, "agenceId=" + props.agenceId + "&InclureNonActif=false")
                .then(() => {
                    props.majRender(agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires!);
                    props.setAjout(false);
                })
            });
        }
    };

    const handleDesactivateValidate = () => {
        desactiverAgenceCoordonneesBancairesFeature(props.agenceId, props.coordonneesBancaires.id)
            .then(() => {
            message.info('AgenceCoordonneesBancaires desactivee');
            filtrerAgenceCoordonneesBancairesFeature(props.agenceId, "agenceId=" + props.agenceId + "&InclureNonActif=false")
            .then(() => {
                props.majRender(agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires!);
                props.setChange(false);
            })
        });
    }

    return (
        <>
            <Drawer
                title={props.ajout ? "Ajouter coordonnees" : props.change ? "Modifier coordonnees" : undefined}
                placement="right"
                onClose={handleCancel}
                open={props.ajout || props.change}
                closable={false}
                footer={
                    <Flex justify="space-between">
                        <Button size="large" style={{ borderColor: "gray", color: "gray" }} onClick={handleCancel}>
                            Annuler
                        </Button>
                        <Button size="large" style={{ borderColor: "green", color: "green" }} onClick={handleChangeValidate}>
                            Valider
                        </Button>
                    </Flex>
                }
            >
                <Form>
                    {props.change ?
                        <>
                            <Popconfirm
                                title="Desactiver la coordonnee bancaire ?"
                                onConfirm={handleDesactivateValidate}
                                okText="Oui"
                                cancelText="Non"
                            >
                                <Button danger>Desactiver</Button>
                            </Popconfirm>
                            <Divider />
                        </>                        
                        : undefined
                    }
                    <Form.Item>
                        <DropdownSelect element={props.type} value={props.type} items={coordonneesBancairesTypeItems} onclick={handleTypeMenuClick} allowclear={false} disabled={true} />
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
                </Form>
            </Drawer>
        </>
    );
});
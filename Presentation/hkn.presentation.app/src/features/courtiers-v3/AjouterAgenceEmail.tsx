/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, CloseOutlined } from "@ant-design/icons";
import { Button, Drawer, Form, Input, message, Space } from "antd";
import { observer } from "mobx-react-lite";
import { SetStateAction } from "react";
import { AgenceEmail, AjouterAgenceEmailCommand, ModifierAgenceEmailCommand } from "../../app/models/courtiers/agences/AgenceEmail";
import { emailFonctionItems } from "../../app/models/courtiers/common/EmailFonction";
import { useStore } from "../../app/stores/Store";
import DropdownSelect from "../composants/DropdownSelect";


interface IMyProps {
    majRender: (email: AgenceEmail[]) => void, agenceId: string, ajout: boolean, setAjout, change: boolean, setChange, email: AgenceEmail
    fonction, setFonction, adresseMail, setAdresseMail, libelle, setLibelle, emailDefaut: boolean
}

export default observer(function AjouterAgenceEmail(props: IMyProps) {
    const { agenceEmailStore } = useStore();
    const { ajouterAgenceEmailFeature, filtrerAgenceEmailFeature, modifierAgenceEmailFeature } = agenceEmailStore;
    

    const handleFonctionMenuClick = (e: { key: SetStateAction<string>; }) => {
        props.setFonction(e);
        message.info('Vous avez selectionne le fonction ' + e);
    };

    const handleAdresseMailChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setAdresseMail(event.currentTarget.value);
    }

    const handleLibelleChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setLibelle(event.currentTarget.value);
    }

    const handleCancel = () => {
        props.setChange(false);
        props.setAjout(false);
    };

    const handleChangeValidate = () => {

        if (props.change) {
            const newEmail = new AgenceEmail(props.email);
            newEmail.adresseMail = props.adresseMail;
            newEmail.libelle = props.libelle;

            const command = new ModifierAgenceEmailCommand();
            command.email = newEmail;
            modifierAgenceEmailFeature(props.agenceId, command)
            .then(() => {
                message.info('AgenceEmail mise a jour');
                filtrerAgenceEmailFeature(props.agenceId, "agenceId=" + props.agenceId + "&InclureNonActif=false")
                .then(() => {
                    props.majRender(agenceEmailStore.AgencesEmails!);
                    props.setChange(false);
                    props.setAjout(false);
                })
            });
        }
        if (props.ajout) {
            const command = new AjouterAgenceEmailCommand();
            command.agenceId = props.agenceId;
            command.fonction = props.fonction;
            command.adresseMail = props.adresseMail;
            command.libelle = props.libelle;

            ajouterAgenceEmailFeature(props.agenceId, command)
            .then(() => {
                message.info('AgenceEmail ajoutee');
                filtrerAgenceEmailFeature(props.agenceId, "agenceId=" + props.agenceId + "&InclureNonActif=false")
                .then(() => {
                    props.majRender(agenceEmailStore.AgencesEmails!);
                    props.setAjout(false);
                    props.setChange(false);
                })
            });
        }
    };

    return (
        <>
            <Drawer
                title={props.ajout ? "Ajouter email" : props.change ? "Modifier email" : undefined}
                placement="right"
                onClose={handleCancel}
                open={props.ajout || props.change}
                closable={false}
                extra={
                    <Space>
                        <Button shape="circle" style={{ borderColor: "gray" }} onClick={handleCancel}>
                            <CloseOutlined style={{ color: "gray" }} />
                        </Button>
                        <Button shape="circle" style={{ borderColor: "green" }} onClick={handleChangeValidate}>
                            <CheckOutlined style={{ color: "green" }} />
                        </Button>
                    </Space>
                }
            >
                <Form>
                    <Form.Item>
                        <DropdownSelect element={props.fonction} value={props.fonction} items={emailFonctionItems} onclick={handleFonctionMenuClick} disabled={props.emailDefaut} />
                    </Form.Item>
                    <Form.Item>
                        <Input placeholder="AdresseMail" showCount maxLength={100} onChange={handleAdresseMailChange} value={props.adresseMail} />
                    </Form.Item>
                    <Form.Item>
                        <Input placeholder="Libelle" showCount maxLength={10} onChange={handleLibelleChange} value={props.libelle} />
                    </Form.Item>
                </Form>
            </Drawer>
        </>
    );
});
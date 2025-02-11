/* eslint-disable react-refresh/only-export-components */
import { Drawer, Flex, Form, Input, message } from "antd";
import { observer } from "mobx-react-lite";
import { AgenceEmail, AjouterAgenceEmailCommand, ModifierAgenceEmailCommand } from "../../app/models/courtiers/agences/AgenceEmail";
import { EmailFonctionEnum, emailFonctionItems } from "../../app/models/courtiers/common/EmailFonctionEnum";
import { useStore } from "../../app/stores/Store";
import ActionButton from "../composants/ActionButton";
import DropdownSelect from "../composants/DropdownSelect";
import NeutralButton from "../composants/NeutralButton";
import ReturnDiv from "../composants/ReturnDiv";


interface IMyProps {
    agenceId: string,
    email: AgenceEmail,
    setEmails: (arg0: AgenceEmail[]) => void, 
    fonction: EmailFonctionEnum | string, setFonction: (arg0: EmailFonctionEnum | string) => void,
    adresseMail: string | undefined, setAdresseMail: (arg0: string) => void,
    libelle: string, setLibelle: (arg0: string) => void,
    ajout: boolean, setAjout: (arg0: boolean) => void,
    change: boolean, setChange: (arg0: boolean) => void,
    emailDefaut: boolean
}

export default observer(function ModifierAgenceEmail(props: IMyProps) {
    const { agenceEmailStore } = useStore();
    const { ajouterAgenceEmailFeature, filtrerAgenceEmailFeature, modifierAgenceEmailFeature } = agenceEmailStore;
    

    const handleFonctionMenuClick = (e: string) => {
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
                            const mails = agenceEmailStore.AgencesEmails;
                            props.setEmails(mails == undefined ? [] : mails);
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
                            const mails = agenceEmailStore.AgencesEmails;
                            props.setEmails(mails == undefined ? [] : mails);
                            props.setAjout(false);
                            props.setChange(false);
                        })
                });
        }
    };

    return (
        <ReturnDiv
            content={
                <Drawer
                    title={props.ajout ? "Ajouter email" : props.change ? "Modifier email" : undefined}
                    placement="right"
                    onClose={handleCancel}
                    width={600}
                    open={props.ajout || props.change}
                    closable={false}
                    footer={
                        <Flex justify="space-between">
                            <NeutralButton shape="default" size="large" content="Annuler" onClick={handleCancel} />
                            <ActionButton shape="default" size="large" content="Valider" onClick={handleChangeValidate} />
                        </Flex>
                    }
                >
                    <Form>
                        <Form.Item>
                            <DropdownSelect
                                element={props.fonction}
                                value={props.fonction}
                                items={emailFonctionItems}
                                onclick={handleFonctionMenuClick}
                                disabled={props.emailDefaut}
                            />
                        </Form.Item>
                        <Form.Item>
                            <Input placeholder="AdresseMail" showCount maxLength={100} onChange={handleAdresseMailChange} value={props.adresseMail} />
                        </Form.Item>
                        <Form.Item>
                            <Input placeholder="Libelle" showCount maxLength={10} onChange={handleLibelleChange} value={props.libelle} />
                        </Form.Item>
                    </Form>
                </Drawer>
            }
        />
    );
});
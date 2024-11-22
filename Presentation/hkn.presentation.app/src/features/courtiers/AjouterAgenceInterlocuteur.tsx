/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined } from "@ant-design/icons";
import { Button, Form, Input, message, Space } from "antd";
import { observer } from "mobx-react-lite";
import { SetStateAction } from "react";
import { useStore } from "../../app/stores/Store";
import DropdownSelect from "../composants/DropdownSelect";
import { AjouterInterlocuteurCommand, Interlocuteur, ModifierInterlocuteurCommand } from "../../app/models/courtiers/interlocuteurs/Interlocuteur";
import { interlocuteurRoleItems } from "../../app/models/courtiers/interlocuteurs/InterlocuteurRole";
import { interlocuteurCiviliteItems } from "../../app/models/courtiers/interlocuteurs/InterlocuteurCivilite";
import { AjouterInterlocuteurTelephoneCommand, InterlocuteurTelephone, ModifierInterlocuteurTelephoneCommand } from "../../app/models/courtiers/interlocuteurs/InterlocuteurTelephone";
import { AjouterInterlocuteurEmailCommand, InterlocuteurEmail, ModifierInterlocuteurEmailCommand } from "../../app/models/courtiers/interlocuteurs/InterlocuteurEmail";
import { EmailFonction } from "../../app/models/courtiers/common/EmailFonction";
import { TelephoneFonction } from "../../app/models/courtiers/common/TelephoneFonction";


interface IMyProps {
    setInterlocuteurs, setInterlocuteurEmails, setInterlocuteurTelephones, agenceId: string, ajout: boolean, setAjout, change: boolean, setChange, 
    interlocuteur: Interlocuteur, statut, setStatut, role, setRole, civilite, setCivilite, nom, setNom, prenom, setPrenom, email: InterlocuteurEmail, 
    adresseMail, setAdresseMail, telephone: InterlocuteurTelephone, numeroTelephone, setNumeroTelephone, representantLegal: boolean
}

export default observer(function AjouterAgenceInterlocuteur(props: IMyProps) {
    const { interlocuteurStore, interlocuteurEmailStore, interlocuteurTelephoneStore } = useStore();
    const { ajouterInterlocuteurFeature, filtrerInterlocuteursFeature, modifierInterlocuteurFeature } = interlocuteurStore;
    const { ajouterInterlocuteurEmailFeature, filtrerInterlocuteurEmailFeature, modifierInterlocuteurEmailFeature } = interlocuteurEmailStore;
    const { ajouterInterlocuteurTelephoneFeature, filtrerInterlocuteurTelephoneFeature, modifierInterlocuteurTelephoneFeature } = interlocuteurTelephoneStore;


    const handleRoleMenuClick = (e: { key: SetStateAction<string>; }) => {
        props.setRole(e);
    };

    const handleCiviliteMenuClick = (e: { key: SetStateAction<string>; }) => {
        props.setCivilite(e);
    };

    const handleAdresseMailChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setAdresseMail(event.currentTarget.value);
    }

    const handleTelephoneChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setNumeroTelephone(event.currentTarget.value);
    }

    const handleNomChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setNom(event.currentTarget.value);
    }

    const handlePrenomChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setPrenom(event.currentTarget.value);
    }
    
    const creerInterlocuteur = () => {
        const command = new AjouterInterlocuteurCommand();
        command.agenceId = props.agenceId;
        command.nom = props.nom;
        command.prenom = props.prenom;
        command.civilite = props.civilite;
        command.role = props.role;
        command.statut = props.statut;

        const updatedInterlocuteurs = ajouterInterlocuteurFeature(props.agenceId, command)
        .then(() => {
            message.info('AgenceInterlocuteur ajoutee');
            return filtrerInterlocuteursFeature("AgenceId=" + props.agenceId + "&Statut=Actif")
                .then(() => {
                    return interlocuteurStore.Interlocuteurs;
                });
        });

        return updatedInterlocuteurs;
    }

    const modifierInterlocuteur = () => {
        const newInterlocuteur = new Interlocuteur(props.interlocuteur);
        newInterlocuteur.statut = props.statut;
        newInterlocuteur.civilite = props.civilite;
        newInterlocuteur.nom = props.nom;
        newInterlocuteur.prenom = props.prenom;

        const commandInterlocuteur = new ModifierInterlocuteurCommand();
        commandInterlocuteur.interlocuteur = newInterlocuteur;

        const updatedInterlocuteurs = modifierInterlocuteurFeature(props.agenceId, commandInterlocuteur)
            .then(() => {
                message.info('Interlocuteur mis a jour');
                return filtrerInterlocuteursFeature("AgenceId=" + props.agenceId + "&Statut=Actif")
                    .then(() => {
                        return interlocuteurStore.Interlocuteurs;
                    });
            })

        return updatedInterlocuteurs;
    }

    const creerEmail = (interlocuteurs: Interlocuteur[]) => {
        const command = new AjouterInterlocuteurEmailCommand();
        command.interlocuteurId = props.interlocuteur.id;
        command.adresseMail = props.adresseMail;
        command.fonction = EmailFonction.Defaut;
        command.libelle = props.interlocuteur.nom + " " + props.interlocuteur.prenom;

        ajouterInterlocuteurEmailFeature(props.agenceId, props.interlocuteur.id, command)
        .then(() => {
            message.info('Email ajoute');

            const interlocuteurEmails = [];
            interlocuteurs.map(interlocuteur => {
                filtrerInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
                    .then(() => {
                        if (interlocuteurEmailStore.InterlocuteursEmail != undefined && interlocuteurEmailStore.InterlocuteursEmail.length > 0) {
                            interlocuteurEmails.push(interlocuteurEmailStore.InterlocuteursEmail[0]);
                            props.setInterlocuteurEmails(interlocuteurEmails);
                        }
                    })
            })
        });
    }

    const modifierEmail = (interlocuteurs: Interlocuteur[]) => {
        const newEmail = new InterlocuteurEmail(props.email);
        newEmail.adresseMail = props.adresseMail;

        const commandEmail = new ModifierInterlocuteurEmailCommand();
        commandEmail.email = newEmail;

        modifierInterlocuteurEmailFeature(props.agenceId, props.interlocuteur.id, commandEmail)
        .then(() => {
            message.info('Email mis a jour');

            const interlocuteurEmails = [];
            interlocuteurs.map(interlocuteur => {
                filtrerInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
                .then(() => {
                    if (interlocuteurEmailStore.InterlocuteursEmail != undefined && interlocuteurEmailStore.InterlocuteursEmail.length > 0) {
                        interlocuteurEmails.push(interlocuteurEmailStore.InterlocuteursEmail[0]);
                        props.setInterlocuteurEmails(interlocuteurEmails);
                    }
                })
            })
        });
    }

    const creerTelephone = (interlocuteurs: Interlocuteur[]) => {
        const command = new AjouterInterlocuteurTelephoneCommand();
        command.interlocuteurId = props.interlocuteur.id;
        command.numeroTelephone = props.numeroTelephone;
        command.fonction = TelephoneFonction.Defaut;
        command.libelle = props.interlocuteur.nom + " " + props.interlocuteur.prenom;

        ajouterInterlocuteurTelephoneFeature(props.agenceId, props.interlocuteur.id, command)
        .then(() => {
            message.info('Telephone ajoute');

            const interlocuteurTelephones = [];
            interlocuteurs.map(interlocuteur => {
                filtrerInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
                .then(() => {
                    if (interlocuteurTelephoneStore.InterlocuteursTelephone != undefined && interlocuteurTelephoneStore.InterlocuteursTelephone.length > 0) {
                        interlocuteurTelephones.push(interlocuteurTelephoneStore.InterlocuteursTelephone[0]);
                        props.setInterlocuteurTelephones(interlocuteurTelephones);
                    }
                })
            })
        });
    }

    const modifierTelephone = (interlocuteurs: Interlocuteur[]) => {
        const newTelephone = new InterlocuteurTelephone(props.telephone);
        newTelephone.numeroTelephone = props.numeroTelephone;

        const commandTelephone = new ModifierInterlocuteurTelephoneCommand();
        commandTelephone.telephone = newTelephone;

        modifierInterlocuteurTelephoneFeature(props.agenceId, props.interlocuteur.id, commandTelephone)
        .then(() => {
            message.info('Telephone mis a jour');

            const interlocuteurTelephones = [];
            interlocuteurs.map(interlocuteur => {
                filtrerInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
                .then(() => {
                    if (interlocuteurTelephoneStore.InterlocuteursTelephone != undefined && interlocuteurTelephoneStore.InterlocuteursTelephone.length > 0) {
                        interlocuteurTelephones.push(interlocuteurTelephoneStore.InterlocuteursTelephone[0]);
                        props.setInterlocuteurTelephones(interlocuteurTelephones);
                    }
                })
            })
        });
    }

    const handleChangeValidate = () => {
        if (props.change) {
            
            modifierInterlocuteur()
            .then(updatedInterlocuteurs => {
                if (props.email != undefined && props.email.adresseMail != props.adresseMail)
                    modifierEmail(updatedInterlocuteurs);
                if (props.telephone != undefined && props.telephone.numeroTelephone != props.numeroTelephone) 
                    modifierTelephone(updatedInterlocuteurs);

                props.setInterlocuteurs(updatedInterlocuteurs?.sort((a, b) => a.role == "RepresentantLegal" ? -1 : 1));
                props.setChange(false);
                props.setAjout(false);
            })
        }
        if (props.ajout) {
            creerInterlocuteur()
            .then(updatedInterlocuteurs => {
                if (props.email == undefined && props.adresseMail != undefined && props.adresseMail != "")
                    creerEmail(updatedInterlocuteurs);
                if (props.telephone == undefined && props.numeroTelephone != undefined && props.numeroTelephone != "")
                    creerTelephone(updatedInterlocuteurs);

                props.setInterlocuteurs(updatedInterlocuteurs?.sort((a, b) => a.role == "RepresentantLegal" ? -1 : 1));
                props.setChange(false);
                props.setAjout(false);
            });
        }
    };

    return (
        <>
            <Form
                name="layout-multiple-horizontal"
                layout="horizontal"
                style={{
                    maxWidth: 800,
                    //border: "1px solid lightGray",
                    borderRadius: "10px",
                    padding: "10px",
                    marginBottom: "10px"
                }}
                labelCol={{
                    span: 4,
                }}
                wrapperCol={{
                    span: 24,
                }}
            >
                <Space>
                    <Space>
                        <Form.Item>
                            <DropdownSelect element={props.role} value={props.role} items={interlocuteurRoleItems} onclick={handleRoleMenuClick} allowclear={false} disabled={props.representantLegal} />
                        </Form.Item>
                        <Form.Item>
                            <DropdownSelect element={props.civilite} value={props.civilite} items={interlocuteurCiviliteItems} onclick={handleCiviliteMenuClick} allowclear={false} disabled={false}/>
                        </Form.Item>
                        <Form.Item>
                            <Input placeholder="Nom" showCount maxLength={100} onChange={handleNomChange} value={props.nom} />
                        </Form.Item>
                        <Form.Item>
                            <Input placeholder="Prenom" showCount maxLength={100} onChange={handlePrenomChange} value={props.prenom} />
                        </Form.Item>
                        <Form.Item>
                            <Input placeholder="Adresse Mail" showCount maxLength={100} onChange={handleAdresseMailChange} value={props.adresseMail} />
                        </Form.Item>
                        <Form.Item>
                            <Input placeholder="Telephone" showCount maxLength={10} onChange={handleTelephoneChange} value={props.numeroTelephone} />
                        </Form.Item>
                        <Form.Item>
                            <Button shape="circle" style={{ borderColor: "green", marginLeft: "10px" }} onClick={handleChangeValidate}>
                                <CheckOutlined style={{ color: "green" }} />
                            </Button>
                        </Form.Item>
                    </Space>
                </Space>
            </Form>
        </>
    );
});
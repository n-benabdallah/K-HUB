/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, CloseOutlined } from "@ant-design/icons";
import { Button, Drawer, Form, Input, message, Popconfirm, Space } from "antd";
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
    setInterlocuteurs,agenceId: string, ajout: boolean, setAjout, change: boolean, setChange, 
    interlocuteur: Interlocuteur, statut, setStatut, role, setRole, civilite, setCivilite, nom, setNom, prenom, setPrenom, email: InterlocuteurEmail, 
    adresseMail, setAdresseMail, telephone: InterlocuteurTelephone, numeroTelephone, setNumeroTelephone, representantLegal: boolean
}

export default observer(function AjouterAgenceInterlocuteur(props: IMyProps) {
    const { interlocuteurStore, interlocuteurEmailStore, interlocuteurTelephoneStore } = useStore();
    const { ajouterInterlocuteurFeature, filtrerInterlocuteursFeature, modifierInterlocuteurFeature, desactiverInterlocuteurFeature } = interlocuteurStore;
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

    const handleCancel = () => {
        props.setChange(false);
        props.setAjout(false);
    };
    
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

    const creerEmail = (interlocueurAjoute, interlocuteurs: Interlocuteur[]) => {
        const command = new AjouterInterlocuteurEmailCommand();
        command.interlocuteurId = interlocueurAjoute.id;
        command.adresseMail = props.adresseMail;
        command.fonction = EmailFonction.Defaut;
        command.libelle = interlocueurAjoute.nom + " " + interlocueurAjoute.prenom;

        ajouterInterlocuteurEmailFeature(props.agenceId, interlocueurAjoute.id, command)
        .then(() => {
            message.info('Email ajoute');

            interlocuteurs.map(interlocuteur => {
                filtrerInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
                    .then(() => {
                        if (interlocuteurEmailStore.InterlocuteursEmail != undefined && interlocuteurEmailStore.InterlocuteursEmail.length > 0) {
                            interlocuteur.email = interlocuteurEmailStore.InterlocuteursEmail[0];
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
            
            interlocuteurs.map(interlocuteur => {
                filtrerInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
                .then(() => {
                    if (interlocuteurEmailStore.InterlocuteursEmail != undefined && interlocuteurEmailStore.InterlocuteursEmail.length > 0) {
                        interlocuteur.email = interlocuteurEmailStore.InterlocuteursEmail[0];
                    }
                })
            })
        });
    }

    const creerTelephone = (interlocueurAjoute, interlocuteurs: Interlocuteur[]) => {
        const command = new AjouterInterlocuteurTelephoneCommand();
        command.interlocuteurId = interlocueurAjoute.id;
        command.numeroTelephone = props.numeroTelephone;
        command.fonction = TelephoneFonction.Defaut;
        command.libelle = interlocueurAjoute.nom + " " + interlocueurAjoute.prenom;

        ajouterInterlocuteurTelephoneFeature(props.agenceId, interlocueurAjoute.id, command)
        .then(() => {
            message.info('Telephone ajoute');

            interlocuteurs.map(interlocuteur => {
                filtrerInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
                .then(() => {
                    if (interlocuteurTelephoneStore.InterlocuteursTelephone != undefined && interlocuteurTelephoneStore.InterlocuteursTelephone.length > 0) {
                        interlocuteur.telephone = interlocuteurTelephoneStore.InterlocuteursTelephone[0];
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

            interlocuteurs.map(interlocuteur => {
                filtrerInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
                .then(() => {
                    if (interlocuteurTelephoneStore.InterlocuteursTelephone != undefined && interlocuteurTelephoneStore.InterlocuteursTelephone.length > 0) {
                        interlocuteur.telephone = interlocuteurTelephoneStore.InterlocuteursTelephone[0];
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
                else if (props.email == undefined && props.adresseMail != undefined && props.adresseMail != "")
                    creerEmail(interlocuteurStore.Interlocuteur, updatedInterlocuteurs);
                if (props.telephone != undefined && props.telephone.numeroTelephone != props.numeroTelephone) 
                    modifierTelephone(updatedInterlocuteurs);
                else if (props.telephone == undefined && props.numeroTelephone != undefined && props.numeroTelephone != "")
                    creerTelephone(interlocuteurStore.Interlocuteur, updatedInterlocuteurs);

                props.setInterlocuteurs(updatedInterlocuteurs?.sort((a, b) => a.role == "RepresentantLegal" ? -1 : 1));
                props.setChange(false);
                props.setAjout(false);
            })
        }
        if (props.ajout) {
            creerInterlocuteur()
            .then(updatedInterlocuteurs => {
                if (props.email == undefined && props.adresseMail != undefined && props.adresseMail != "")
                    creerEmail(interlocuteurStore.Interlocuteur, updatedInterlocuteurs);
                if (props.telephone == undefined && props.numeroTelephone != undefined && props.numeroTelephone != "")
                    creerTelephone(interlocuteurStore.Interlocuteur, updatedInterlocuteurs);

                props.setInterlocuteurs(updatedInterlocuteurs?.sort((a, b) => a.role == "RepresentantLegal" ? -1 : 1));
                props.setChange(false);
                props.setAjout(false);
            });
        }
    };

    const handleDesactivateInterlocuteur = () => {
        desactiverInterlocuteurFeature(props.agenceId, props.interlocuteur.id)
        .then(() => {
            message.info('Interlocuteur mis a jour');
            return filtrerInterlocuteursFeature("AgenceId=" + props.agenceId + "&Statut=Actif")
                .then(() => {
                    props.setInterlocuteurs(interlocuteurStore.Interlocuteurs?.sort((a, b) => a.role == "RepresentantLegal" ? -1 : 1));
                    props.setChange(false);
                    props.setAjout(false);
                })
        })
    };

    return (
        <>
            <Drawer
                title={props.ajout ? "Ajouter interlocuteur" : props.change ? "Modifier interlocuteur" : undefined}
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
                        <DropdownSelect element={props.role} value={props.role} items={interlocuteurRoleItems} onclick={handleRoleMenuClick} disabled={props.representantLegal} />
                    </Form.Item>
                    <Form.Item>
                        <DropdownSelect element={props.civilite} value={props.civilite} items={interlocuteurCiviliteItems} onclick={handleCiviliteMenuClick}/>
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
                    {props.change ?
                        <Popconfirm
                            title="Desactiver l'interlocuteur ?"
                            onConfirm={handleDesactivateInterlocuteur}
                            okText="Oui"
                            cancelText="Non"
                        >
                            <Button danger>Desactiver</Button>
                        </Popconfirm>
                        :undefined
                      }
                </Form>
            </Drawer>
        </>
    );
});
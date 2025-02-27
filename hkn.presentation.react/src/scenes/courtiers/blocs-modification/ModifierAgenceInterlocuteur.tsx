/* eslint-disable react-refresh/only-export-components */
import { Divider } from "@mui/material";
import { Drawer, Flex, Form, Input, message } from "antd";
import { observer } from "mobx-react-lite";
import BoutonAction from "../../../composants/commun/BoutonAction";
import { BoutonShapeEnum, BoutonSizeEnum } from "../../../composants/commun/BoutonEnum";
import BoutonNeutre from "../../../composants/commun/BoutonNeutre";
import BoutonPopup from "../../../composants/commun/BoutonPopup";
import DropdownSelect from "../../../composants/commun/DropdownSelect";
import ReturnDiv from "../../../composants/commun/ReturnDiv";
import { EmailFonctionEnum } from "../../../services/models/courtiers/common/EmailFonctionEnum";
import { TelephoneFonctionEnum } from "../../../services/models/courtiers/common/TelephoneFonctionEnum";
import { Interlocuteur, AjouterInterlocuteurCommand, ModifierInterlocuteurCommand, FiltrerInterlocuteurCommand } from "../../../services/models/courtiers/interlocuteurs/Interlocuteur";
import { InterlocuteurCiviliteEnum, interlocuteurCiviliteItems } from "../../../services/models/courtiers/interlocuteurs/InterlocuteurCiviliteEnum";
import { InterlocuteurEmail, ModifierInterlocuteurEmailCommand, AjouterInterlocuteurEmailCommand } from "../../../services/models/courtiers/interlocuteurs/InterlocuteurEmail";
import { InterlocuteurRoleEnum, interlocuteurRoleItems } from "../../../services/models/courtiers/interlocuteurs/InterlocuteurRoleEnum";
import { InterlocuteurStatutEnum } from "../../../services/models/courtiers/interlocuteurs/InterlocuteurStatutEnum";
import { InterlocuteurTelephone, ModifierInterlocuteurTelephoneCommand, AjouterInterlocuteurTelephoneCommand } from "../../../services/models/courtiers/interlocuteurs/InterlocuteurTelephone";
import { useStore } from "../../../services/stores/Store";

interface IMyProps {
    agenceId: string,
    interlocuteur: Interlocuteur, setInterlocuteur: (arg0: Interlocuteur) => void,
    interlocuteurs: Interlocuteur[], setInterlocuteurs: (arg0: Interlocuteur[]) => void,
    statut: string | InterlocuteurStatutEnum, setStatut: (arg0: string | InterlocuteurStatutEnum) => void,
    role: string | InterlocuteurRoleEnum, setRole: (arg0: string | InterlocuteurRoleEnum) => void,
    civilite: string | InterlocuteurCiviliteEnum, setCivilite: (arg0: string | InterlocuteurCiviliteEnum) => void,
    nom: string, setNom: (arg0: string) => void,
    prenom: string, setPrenom: (arg0: string) => void, 
    adresseMail: string | undefined, setAdresseMail: (arg0: string) => void,
    numeroTelephone: string | undefined, setNumeroTelephone: (arg0: string) => void,
    ajout: boolean, setAjout: (arg0: boolean) => void,
    change: boolean, setChange: (arg0: boolean) => void,
    representantLegal: boolean
}

export default observer(function ModifierAgenceInterlocuteur(props: IMyProps) {
    const { interlocuteurStore, interlocuteurEmailStore, interlocuteurTelephoneStore } = useStore();
    const { ajouterInterlocuteurFeature, filtrerInterlocuteursFeature, modifierInterlocuteurFeature, desactiverInterlocuteurFeature } = interlocuteurStore;
    const { ajouterInterlocuteurEmailFeature, modifierInterlocuteurEmailFeature } = interlocuteurEmailStore;
    const { ajouterInterlocuteurTelephoneFeature, modifierInterlocuteurTelephoneFeature } = interlocuteurTelephoneStore;


    const handleRoleMenuClick = (e: string) => {
        props.setRole(e);
    };

    const handleCiviliteMenuClick = (e: string) => {
        props.setCivilite(e);
    };

    const handleNomChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setNom(event.currentTarget.value);
    }

    const handlePrenomChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setPrenom(event.currentTarget.value);
    }

    const handleAdresseMailChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setAdresseMail(event.currentTarget.value);
    }

    const handleTelephoneChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setNumeroTelephone(event.currentTarget.value);
    }

    const handleCancel = () => {
        props.setChange(false);
        props.setAjout(false);
    };

    const ajoutOrChange = (ajout : boolean)=>  {
        if (ajout) {
            const command = new AjouterInterlocuteurCommand();
            command.agenceId = props.agenceId;
            command.nom = props.nom;
            command.prenom = props.prenom;
            command.civilite = props.civilite;
            command.role = props.role;
            command.statut = props.statut;

            return ajouterInterlocuteurFeature(props.agenceId, command)
        }
        else {
            const newInterlocuteur = new Interlocuteur(props.interlocuteur);
            newInterlocuteur.statut = props.statut;
            newInterlocuteur.role = props.role;
            newInterlocuteur.civilite = props.civilite;
            newInterlocuteur.nom = props.nom;
            newInterlocuteur.prenom = props.prenom;

            const commandInterlocuteur = new ModifierInterlocuteurCommand();
            commandInterlocuteur.interlocuteur = newInterlocuteur;

            return modifierInterlocuteurFeature(props.agenceId, commandInterlocuteur)
        }
    }

    const handleChangeValidate = () => {
        ajoutOrChange(props.ajout)
            .then(() => {
                message.info('AgenceInterlocuteur ajoutee');
                props.setInterlocuteur(interlocuteurStore.Interlocuteur!);

                const interlocuteurFiltre = new FiltrerInterlocuteurCommand();
                interlocuteurFiltre.agenceId = props.agenceId;
                interlocuteurFiltre.statut = InterlocuteurStatutEnum.Actif;
                filtrerInterlocuteursFeature(interlocuteurFiltre)
                    .then(() => {
                        console.log(interlocuteurStore.Interlocuteurs);

                        (interlocuteurStore.Interlocuteurs)?.map(interlocuteur => {
                            if (interlocuteur.id == interlocuteurStore.Interlocuteur?.id) {
                                const currentIntEmail = props.interlocuteurs.filter(int => int.id == interlocuteur.id)[0]?.email;

                                if (currentIntEmail != undefined && currentIntEmail.adresseMail != props.adresseMail) {
                                    const newEmail = new InterlocuteurEmail(currentIntEmail);
                                    newEmail.adresseMail = props.adresseMail;

                                    const commandEmail = new ModifierInterlocuteurEmailCommand();
                                    commandEmail.email = newEmail;

                                    modifierInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, commandEmail)
                                        .then(() => {
                                            message.info('Email mis a jour');
                                            interlocuteur.email = interlocuteurEmailStore.InterlocuteurEmail;
                                        })
                                }
                                else if (currentIntEmail == undefined && props.adresseMail != undefined && props.adresseMail != "") {
                                    const command = new AjouterInterlocuteurEmailCommand();
                                    command.interlocuteurId = interlocuteur.id;
                                    command.adresseMail = props.adresseMail;
                                    command.fonction = EmailFonctionEnum.Defaut;
                                    command.libelle = props.nom + " " + props.prenom;

                                    ajouterInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, command)
                                        .then(() => {
                                            message.info('Email ajoute');
                                            interlocuteur.email = interlocuteurEmailStore.InterlocuteurEmail;
                                        })
                                }
                                else {
                                    interlocuteur.email = currentIntEmail;
                                }

                                const currentIntTelephone = props.interlocuteurs.filter(int => int.id == interlocuteur.id)[0]?.telephone;

                                if (currentIntTelephone != undefined && currentIntTelephone.numeroTelephone != props.numeroTelephone) {
                                    const newTelephone = new InterlocuteurTelephone(currentIntTelephone);
                                    newTelephone.numeroTelephone = props.numeroTelephone;

                                    const commandTelephone = new ModifierInterlocuteurTelephoneCommand();
                                    commandTelephone.telephone = newTelephone;

                                    modifierInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, commandTelephone)
                                        .then(() => {
                                            message.info('Telephone mis a jour');
                                            interlocuteur.telephone = interlocuteurTelephoneStore.InterlocuteurTelephone;
                                        })
                                }
                                else if (currentIntTelephone == undefined && props.numeroTelephone != undefined && props.numeroTelephone != "") {
                                    const command = new AjouterInterlocuteurTelephoneCommand();
                                    command.interlocuteurId = interlocuteur.id;
                                    command.numeroTelephone = props.numeroTelephone;
                                    command.fonction = TelephoneFonctionEnum.Defaut;
                                    command.libelle = props.nom + " " + props.prenom;

                                    ajouterInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, command)
                                        .then(() => {
                                            message.info('Telephone ajoute');
                                            interlocuteur.telephone = interlocuteurTelephoneStore.InterlocuteurTelephone;
                                        })
                                }
                                else {
                                    interlocuteur.telephone = currentIntTelephone;
                                }
                            }
                            else {
                                interlocuteur.email = props.interlocuteurs.filter(int => int.id == interlocuteur.id)[0]?.email;
                                interlocuteur.telephone = props.interlocuteurs.filter(int => int.id == interlocuteur.id)[0]?.telephone;
                            }
                        })
                    })
                    .then(() => {
                        const int = interlocuteurStore.Interlocuteurs;
                        props.setInterlocuteurs(int == undefined ? [] : int);
                        props.setChange(false);
                        props.setAjout(false);
                    })
            })
    };

    const handleDesactivateInterlocuteur = () => {
        desactiverInterlocuteurFeature(props.agenceId, props.interlocuteur.id)
            .then(() => {
                message.info('Interlocuteur mis a jour');

                const interlocuteurFiltre = new FiltrerInterlocuteurCommand();
                interlocuteurFiltre.agenceId = props.agenceId;
                interlocuteurFiltre.statut = InterlocuteurStatutEnum.Actif;
                return filtrerInterlocuteursFeature(interlocuteurFiltre)
                    .then(() => {
                        const int = interlocuteurStore.Interlocuteurs?.sort((a) => a.role == InterlocuteurRoleEnum.RepresentantLegal ? -1 : 1);
                        props.setInterlocuteurs(int == undefined ? [] : int);
                        props.setChange(false);
                        props.setAjout(false);
                    })
            })
    };

    return (
        <ReturnDiv
            content={
                <Drawer
                    title={props.ajout ? "Ajouter interlocuteur" : props.change ? "Modifier interlocuteur" : undefined}
                    placement="right"
                    onClose={handleCancel}
                    width={"35%"}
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
                                    texte="Desactiver l'interlocuteur ?"
                                    shape={BoutonShapeEnum.default}
                                    size={BoutonSizeEnum.large}
                                    content="Desactiver"
                                    onClick={handleDesactivateInterlocuteur}
                                />
                                <br />
                                <br />
                                <Divider />
                                <br />
                            </>
                            : undefined
                        }
                        <Form.Item>
                            <DropdownSelect
                                element={props.role}
                                value={props.role}
                                items={interlocuteurRoleItems}
                                onclick={handleRoleMenuClick}
                                disabled={props.representantLegal}
                            />
                        </Form.Item>
                        <Form.Item>
                            <DropdownSelect
                                element={props.civilite}
                                value={props.civilite}
                                items={interlocuteurCiviliteItems}
                                onclick={handleCiviliteMenuClick}
                            />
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
                    </Form>
                </Drawer>
            }
        />
    );
});
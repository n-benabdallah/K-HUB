/* eslint-disable react-refresh/only-export-components */
import { Divider } from "@mui/material";
import { Drawer, Flex, Form, Input, message, Popconfirm } from "antd";
import { observer } from "mobx-react-lite";
import { SetStateAction } from "react";
import { EmailFonction } from "../../app/models/courtiers/common/EmailFonction";
import { TelephoneFonction } from "../../app/models/courtiers/common/TelephoneFonction";
import { AjouterInterlocuteurCommand, Interlocuteur, ModifierInterlocuteurCommand } from "../../app/models/courtiers/interlocuteurs/Interlocuteur";
import { interlocuteurCiviliteItems } from "../../app/models/courtiers/interlocuteurs/InterlocuteurCivilite";
import { AjouterInterlocuteurEmailCommand, InterlocuteurEmail, ModifierInterlocuteurEmailCommand } from "../../app/models/courtiers/interlocuteurs/InterlocuteurEmail";
import { interlocuteurRoleItems } from "../../app/models/courtiers/interlocuteurs/InterlocuteurRole";
import { AjouterInterlocuteurTelephoneCommand, InterlocuteurTelephone, ModifierInterlocuteurTelephoneCommand } from "../../app/models/courtiers/interlocuteurs/InterlocuteurTelephone";
import { useStore } from "../../app/stores/Store";
import ActionButton from "../composants/ActionButton";
import DangerButton from "../composants/DangerButton";
import DropdownSelect from "../composants/DropdownSelect";
import NeutralButton from "../composants/NeutralButton";


interface IMyProps {
    interlocuteurs, setInterlocuteurs,agenceId: string, ajout: boolean, setAjout, change: boolean, setChange, 
    interlocuteur: Interlocuteur, setInterlocuteur, statut, setStatut, role, setRole, civilite, setCivilite, nom, setNom, prenom, setPrenom, 
    adresseMail, setAdresseMail, numeroTelephone, setNumeroTelephone, representantLegal: boolean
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
    
    const creerInterlocuteur = () => {
        const command = new AjouterInterlocuteurCommand();
        command.agenceId = props.agenceId;
        command.nom = props.nom;
        command.prenom = props.prenom;
        command.civilite = props.civilite;
        command.role = props.role;
        command.statut = props.statut;

        const feature = ajouterInterlocuteurFeature(props.agenceId, command)
            .then(() => {
                message.info('AgenceInterlocuteur ajoutee');
                props.setInterlocuteur(interlocuteurStore.Interlocuteur);
                //const intList = props.interlocuteurs;
                //intList.add(interlocuteurStore.Interlocuteur);
                //props.setInterlocuteurs(intList.sort((a, b) => a.role == "RepresentantLegal" ? -1 : 1));

                // TODO : obligée de filtrer pour que la liste du store soit ausi à jour que la liste locale, donc obligée de filtrer
                // les mails et telephones aussi derriere pour chaque interlocuteur recupéré
                // => seule manière d'etre 100% accurate et à jour partout

                //filtrerInterlocuteursFeature("AgenceId=" + props.agenceId + "&Statut=Actif")
                //.then(() => {
                //    props.setInterlocuteurs(interlocuteurStore.Interlocuteurs?.sort((a, b) => a.role == "RepresentantLegal" ? -1 : 1));
                //});

                //return filtrerInterlocuteursFeature("AgenceId=" + props.agenceId + "&Statut=Actif")
                //    .then(() => {
                //        return interlocuteurStore.Interlocuteurs;
                //    });

                filtrerInterlocuteursFeature("AgenceId=" + props.agenceId + "&Statut=Actif")
                .then(() => {
                    console.log(interlocuteurStore.Interlocuteurs);

                    (interlocuteurStore.Interlocuteurs)?.map(interlocuteur => {
                        filtrerInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id + "&fonction=Defaut")
                        .then(() => {
                            if (interlocuteurEmailStore.InterlocuteursEmail != undefined && interlocuteurEmailStore.InterlocuteursEmail.length > 0)
                                interlocuteur.email = interlocuteurEmailStore.InterlocuteursEmail[0];
                        });

                        filtrerInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id + "&fonction=Defaut")
                        .then(() => {
                            if (interlocuteurTelephoneStore.InterlocuteursTelephone != undefined && interlocuteurTelephoneStore.InterlocuteursTelephone.length > 0)
                                interlocuteur.telephone = interlocuteurTelephoneStore.InterlocuteursTelephone[0];
                        })
                    })
                })
                .then(() => {
                    console.log(interlocuteurStore.Interlocuteurs);
                    props.setInterlocuteurs(interlocuteurStore.Interlocuteurs);
                })
                //.then(() => {
                //    const noms = [];
                //    const sortedInterlocuteursList = agenceStore.AgenceInterlocuteurs?.sort((a, b) => a.role == "RepresentantLegal" ? -1 : 1);
                //    setLocalInterlocuteurs(sortedInterlocuteursList);
                //    sortedInterlocuteursList?.map(e => (
                //        noms.push({ label: e.nom + " " + e.prenom, value: e.id })
                //    ));
                //    setInterlocuteursNoms(noms);
                //})
            });

        return feature;
    }

    const modifierInterlocuteur = () => {
        const newInterlocuteur = new Interlocuteur(props.interlocuteur);
        newInterlocuteur.statut = props.statut;
        newInterlocuteur.role = props.role;
        newInterlocuteur.civilite = props.civilite;
        newInterlocuteur.nom = props.nom;
        newInterlocuteur.prenom = props.prenom;

        const commandInterlocuteur = new ModifierInterlocuteurCommand();
        commandInterlocuteur.interlocuteur = newInterlocuteur;

        const feature = modifierInterlocuteurFeature(props.agenceId, commandInterlocuteur)
        .then(() => {
            message.info('Interlocuteur mis a jour');
            props.setInterlocuteur(interlocuteurStore.Interlocuteur);
            //props.setInterlocuteur(interlocuteurStore.Interlocuteur);
            //const intList = props.interlocuteurs;
            //intList.filter(int => int.id == props.interlocuteur.id)[0] = interlocuteurStore.Interlocuteur;
            //props.setInterlocuteurs(intList.sort((a, b) => a.role == "RepresentantLegal" ? -1 : 1));
            //filtrerInterlocuteursFeature("AgenceId=" + props.agenceId + "&Statut=Actif")
            //.then(() => {
            //    props.setInterlocuteurs(interlocuteurStore.Interlocuteurs?.sort((a, b) => a.role == "RepresentantLegal" ? -1 : 1));
            //    //return interlocuteurStore.Interlocuteurs;
            //});
            filtrerInterlocuteursFeature("AgenceId=" + props.agenceId + "&Statut=Actif")
            .then(() => {
                console.log(interlocuteurStore.Interlocuteurs);

                (interlocuteurStore.Interlocuteurs)?.map(interlocuteur => {
                    filtrerInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id + "&fonction=Defaut")
                    .then(() => {
                        if (interlocuteurEmailStore.InterlocuteursEmail != undefined && interlocuteurEmailStore.InterlocuteursEmail.length > 0)
                            interlocuteur.email = interlocuteurEmailStore.InterlocuteursEmail[0];
                    });

                    filtrerInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id + "&fonction=Defaut")
                    .then(() => {
                        if (interlocuteurTelephoneStore.InterlocuteursTelephone != undefined && interlocuteurTelephoneStore.InterlocuteursTelephone.length > 0)
                            interlocuteur.telephone = interlocuteurTelephoneStore.InterlocuteursTelephone[0];
                    })
                })
            })
            .then(() => {
                console.log(interlocuteurStore.Interlocuteurs);
                props.setInterlocuteurs(interlocuteurStore.Interlocuteurs);
            })
        })

        return feature;
    }

    const creerEmail = (/*interlocueurAjoute, interlocuteurs: Interlocuteur[]*/) => {
        const command = new AjouterInterlocuteurEmailCommand();
        command.interlocuteurId = props.interlocuteur.id;
        command.adresseMail = props.adresseMail;
        command.fonction = EmailFonction.Defaut;
        command.libelle = props.interlocuteur.nom + " " + props.interlocuteur.prenom;

        ajouterInterlocuteurEmailFeature(props.agenceId, props.interlocuteur.id, command)
        .then(() => {
            message.info('Email ajoute');
            const int = props.interlocuteur
            int.email = interlocuteurEmailStore.InterlocuteurEmail;
            props.setInterlocuteur(int);
            const intList = props.interlocuteurs;
            intList.filter(int => int.id == props.interlocuteur.id)[0].email = interlocuteurEmailStore.InterlocuteurEmail;
            props.setInterlocuteurs(intList);

            //interlocuteurs.map(interlocuteur => {
            //    filtrerInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
            //        .then(() => {
            //            if (interlocuteurEmailStore.InterlocuteursEmail != undefined && interlocuteurEmailStore.InterlocuteursEmail.length > 0) {
            //                interlocuteur.email = interlocuteurEmailStore.InterlocuteursEmail[0];
            //            }
            //        })
            //})
        });
    }

    const modifierEmail = () => {
        const newEmail = new InterlocuteurEmail(props.interlocuteur.email);
        newEmail.adresseMail = props.adresseMail;

        const commandEmail = new ModifierInterlocuteurEmailCommand();
        commandEmail.email = newEmail;

        modifierInterlocuteurEmailFeature(props.agenceId, props.interlocuteur.id, commandEmail)
        .then(() => {
            message.info('Email mis a jour');
            const int = props.interlocuteur
            int.email = interlocuteurEmailStore.InterlocuteurEmail;
            props.setInterlocuteur(int);
            const intList = props.interlocuteurs;
            intList.filter(int => int.id == props.interlocuteur.id)[0].email = interlocuteurEmailStore.InterlocuteurEmail;
            props.setInterlocuteurs(intList);

            //interlocuteurs.map(interlocuteur => {
            //    filtrerInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
            //    .then(() => {
            //        if (interlocuteurEmailStore.InterlocuteursEmail != undefined && interlocuteurEmailStore.InterlocuteursEmail.length > 0) {
            //            interlocuteur.email = interlocuteurEmailStore.InterlocuteursEmail[0];
            //        }
            //    })
            //})
        });
    }

    const creerTelephone = (/*interlocueurAjoute, interlocuteurs: Interlocuteur[]*/) => {
        const command = new AjouterInterlocuteurTelephoneCommand();
        command.interlocuteurId = props.interlocuteur.id;
        command.numeroTelephone = props.numeroTelephone;
        command.fonction = TelephoneFonction.Defaut;
        command.libelle = props.interlocuteur.nom + " " + props.interlocuteur.prenom;

        ajouterInterlocuteurTelephoneFeature(props.agenceId, props.interlocuteur.id, command)
        .then(() => {
            message.info('Telephone ajoute');
            const int = props.interlocuteur
            int.telephone = interlocuteurTelephoneStore.InterlocuteurTelephone;
            props.setInterlocuteur(int);
            const intList = props.interlocuteurs;
            intList.filter(int => int.id == props.interlocuteur.id)[0].telephone = interlocuteurTelephoneStore.InterlocuteurTelephone;
            props.setInterlocuteurs(intList);

            //interlocuteurs.map(interlocuteur => {
            //    filtrerInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
            //    .then(() => {
            //        if (interlocuteurTelephoneStore.InterlocuteursTelephone != undefined && interlocuteurTelephoneStore.InterlocuteursTelephone.length > 0) {
            //            interlocuteur.telephone = interlocuteurTelephoneStore.InterlocuteursTelephone[0];
            //        }
            //    })
            //})
        });
    }

    const modifierTelephone = (/*interlocuteurs: Interlocuteur[]*/) => {
        const newTelephone = new InterlocuteurTelephone(props.interlocuteur.telephone);
        newTelephone.numeroTelephone = props.numeroTelephone;

        const commandTelephone = new ModifierInterlocuteurTelephoneCommand();
        commandTelephone.telephone = newTelephone;

        modifierInterlocuteurTelephoneFeature(props.agenceId, props.interlocuteur.id, commandTelephone)
        .then(() => {
            message.info('Telephone mis a jour');
            const int = props.interlocuteur
            int.telephone = interlocuteurTelephoneStore.InterlocuteurTelephone;
            props.setInterlocuteur(int);
            const intList = props.interlocuteurs;
            intList.filter(int => int.id == props.interlocuteur.id)[0].telephone = interlocuteurTelephoneStore.InterlocuteurTelephone;
            props.setInterlocuteurs(intList);

            //interlocuteurs.map(interlocuteur => {
            //    filtrerInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
            //    .then(() => {
            //        if (interlocuteurTelephoneStore.InterlocuteursTelephone != undefined && interlocuteurTelephoneStore.InterlocuteursTelephone.length > 0) {
            //            interlocuteur.telephone = interlocuteurTelephoneStore.InterlocuteursTelephone[0];
            //        }
            //    })
            //})
        });
    }

    const ajoutOrChange = (ajout : bool)=>  {
        if (ajout) {
            const command = new AjouterInterlocuteurCommand();
            command.agenceId = props.agenceId;
            command.nom = props.nom;
            command.prenom = props.prenom;
            command.civilite = props.civilite;
            command.role = props.role;
            command.statut = props.statut;

            return ajouterInterlocuteurFeature(props.agenceId, command)
        } else {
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
            props.setInterlocuteur(interlocuteurStore.Interlocuteur);

            filtrerInterlocuteursFeature("AgenceId=" + props.agenceId + "&Statut=Actif")
            .then(() => {
                console.log(interlocuteurStore.Interlocuteurs);

                (interlocuteurStore.Interlocuteurs)?.map(interlocuteur => {
                    if (interlocuteur.id == interlocuteurStore.Interlocuteur?.id) {
                        const currentIntEmail = props.interlocuteurs.filter(int => int.id == interlocuteur.id)[0]?.email;

                        if (currentIntEmail != undefined && currentIntEmail.adresseMail != props.adresseMail) {
                            //modifierEmail();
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
                            //creerEmail(/*interlocuteurStore.Interlocuteur, updatedInterlocuteurs*/); // TODO : reprendre ici avec telephones puis avec l'ajout puis voir pourquoi le validate met mal à jour les infos
                            const command = new AjouterInterlocuteurEmailCommand();
                            command.interlocuteurId = interlocuteur.id;
                            command.adresseMail = props.adresseMail;
                            command.fonction = EmailFonction.Defaut;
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
                            //modifierTelephone();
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
                            //creerTelephone(/*interlocuteurStore.Interlocuteur, updatedInterlocuteurs*/); // TODO : reprendre ici avec telephones puis avec l'ajout puis voir pourquoi le validate met mal à jour les infos
                            const command = new AjouterInterlocuteurTelephoneCommand();
                            command.interlocuteurId = interlocuteur.id;
                            command.numeroTelephone = props.numeroTelephone;
                            command.fonction = TelephoneFonction.Defaut;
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

                        //if (interlocuteur.telephone != undefined && interlocuteur.telephone?.numeroTelephone != props.numeroTelephone)
                        //    modifierTelephone();
                        //else if (interlocuteur.telephone == undefined && props.numeroTelephone != undefined && props.numeroTelephone != "")
                        //    creerTelephone(/*interlocuteurStore.Interlocuteur, updatedInterlocuteurs*/);
                    }
                    else {
                        interlocuteur.email = props.interlocuteurs.filter(int => int.id == interlocuteur.id)[0]?.email;
                        interlocuteur.telephone = props.interlocuteurs.filter(int => int.id == interlocuteur.id)[0]?.telephone;
                    }
                })
            })
            .then(() => {
                props.setInterlocuteurs(interlocuteurStore.Interlocuteurs);
                props.setChange(false);
                props.setAjout(false);
            })
        })




        ///////////////////////////////////////////////////////
        //if (props.change) {
        //    modifierInterlocuteur()
        //    .then(() => {
        //        if (props.interlocuteur.email != undefined && props.interlocuteur.email?.adresseMail != props.adresseMail)
        //            modifierEmail();
        //        else if (props.interlocuteur.email == undefined && props.adresseMail != undefined && props.adresseMail != "")
        //            creerEmail(/*interlocuteurStore.Interlocuteur, updatedInterlocuteurs*/); // TODO : reprendre ici avec telephones puis avec l'ajout puis voir pourquoi le validate met mal à jour les infos

        //        if (props.interlocuteur.telephone != undefined && props.interlocuteur.telephone?.numeroTelephone != props.numeroTelephone) 
        //            modifierTelephone();
        //        else if (props.interlocuteur.telephone == undefined && props.numeroTelephone != undefined && props.numeroTelephone != "")
        //            creerTelephone(/*interlocuteurStore.Interlocuteur, updatedInterlocuteurs*/);

        //        //props.setInterlocuteurs(updatedInterlocuteurs?.sort((a, b) => a.role == "RepresentantLegal" ? -1 : 1));
        //        props.setChange(false);
        //        props.setAjout(false);
        //    })
        //}
        //if (props.ajout) {
        //    const command = new AjouterInterlocuteurCommand();
        //    command.agenceId = props.agenceId;
        //    command.nom = props.nom;
        //    command.prenom = props.prenom;
        //    command.civilite = props.civilite;
        //    command.role = props.role;
        //    command.statut = props.statut;

        //    ajouterInterlocuteurFeature(props.agenceId, command)
        //    .then(() => {
        //        message.info('AgenceInterlocuteur ajoutee');
        //        props.setInterlocuteur(interlocuteurStore.Interlocuteur);

        //        filtrerInterlocuteursFeature("AgenceId=" + props.agenceId + "&Statut=Actif")
        //        .then(() => {
        //            console.log(interlocuteurStore.Interlocuteurs);

        //            (interlocuteurStore.Interlocuteurs)?.map(interlocuteur => {
        //                if (interlocuteurStore.Interlocuteur?.id == interlocuteur.id) {
        //                    if (props.adresseMail != undefined && props.adresseMail != "") {
        //                        const command = new AjouterInterlocuteurEmailCommand();
        //                        command.interlocuteurId = interlocuteur.id;
        //                        command.adresseMail = props.adresseMail;
        //                        command.fonction = EmailFonction.Defaut;
        //                        command.libelle = props.nom + " " + props.prenom;

        //                        ajouterInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, command)
        //                            .then(() => {
        //                                message.info('Email ajoute');
        //                                //const int = props.interlocuteur
        //                                interlocuteur.email = interlocuteurEmailStore.InterlocuteurEmail;
        //                                props.setInterlocuteur(interlocuteur);
        //                                //const intList = props.interlocuteurs;
        //                                //intList.filter(int => int.id == props.interlocuteur.id)[0].email = interlocuteurEmailStore.InterlocuteurEmail;
        //                                //props.setInterlocuteurs(intList);

        //                                //interlocuteurs.map(interlocuteur => {
        //                                //    filtrerInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
        //                                //        .then(() => {
        //                                //            if (interlocuteurEmailStore.InterlocuteursEmail != undefined && interlocuteurEmailStore.InterlocuteursEmail.length > 0) {
        //                                //                interlocuteur.email = interlocuteurEmailStore.InterlocuteursEmail[0];
        //                                //            }
        //                                //        })
        //                                //})
        //                            });
        //                    }
        //                    //creerEmail();

        //                    if (props.numeroTelephone != undefined && props.numeroTelephone != "") {
        //                        const command = new AjouterInterlocuteurTelephoneCommand();
        //                        command.interlocuteurId = interlocuteur.id;
        //                        command.numeroTelephone = props.numeroTelephone;
        //                        command.fonction = TelephoneFonction.Defaut;
        //                        command.libelle = props.nom + " " + props.prenom;

        //                        ajouterInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, command)
        //                            .then(() => {
        //                                message.info('Telephone ajoute');
        //                                //const int = interlocuteur
        //                                interlocuteur.telephone = interlocuteurTelephoneStore.InterlocuteurTelephone;
        //                                props.setInterlocuteur(interlocuteur);
        //                                //const intList = props.interlocuteurs;
        //                                //intList.filter(int => int.id == props.interlocuteur.id)[0].telephone = interlocuteurTelephoneStore.InterlocuteurTelephone;
        //                                //props.setInterlocuteurs(intList);

        //                                //interlocuteurs.map(interlocuteur => {
        //                                //    filtrerInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id)
        //                                //    .then(() => {
        //                                //        if (interlocuteurTelephoneStore.InterlocuteursTelephone != undefined && interlocuteurTelephoneStore.InterlocuteursTelephone.length > 0) {
        //                                //            interlocuteur.telephone = interlocuteurTelephoneStore.InterlocuteursTelephone[0];
        //                                //        }
        //                                //    })
        //                                //})
        //                            });
        //                    }
        //                    //creerTelephone();
        //                } else {
        //                    filtrerInterlocuteurEmailFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id + "&fonction=Defaut")
        //                    .then(() => {
        //                        if (interlocuteurEmailStore.InterlocuteursEmail != undefined && interlocuteurEmailStore.InterlocuteursEmail.length > 0)
        //                            interlocuteur.email = interlocuteurEmailStore.InterlocuteursEmail[0];
        //                    });

        //                    filtrerInterlocuteurTelephoneFeature(props.agenceId, interlocuteur.id, "InterlocuteurId=" + interlocuteur.id + "&fonction=Defaut")
        //                    .then(() => {
        //                        if (interlocuteurTelephoneStore.InterlocuteursTelephone != undefined && interlocuteurTelephoneStore.InterlocuteursTelephone.length > 0)
        //                            interlocuteur.telephone = interlocuteurTelephoneStore.InterlocuteursTelephone[0];
        //                    })
        //                    }
        //                })
        //        })
        //        .then(() => {
        //            console.log(interlocuteurStore.Interlocuteurs);
        //            props.setInterlocuteurs(interlocuteurStore.Interlocuteurs);
        //        })
        //    });
        //    //creerInterlocuteur()
        //    //.then(() => {
        //    //    if (props.adresseMail != undefined && props.adresseMail != "")
            //        creerEmail();
            //    if (props.numeroTelephone != undefined && props.numeroTelephone != "")
            //        creerTelephone();

            //    //props.setInterlocuteurs(updatedInterlocuteurs?.sort((a, b) => a.role == "RepresentantLegal" ? -1 : 1));
            //    props.setChange(false);
            //    props.setAjout(false);
            //});
        //}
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
                footer={
                    <Flex justify="space-between">
                        <NeutralButton content={"Annuler"} size="large" onClick={handleCancel} shape={undefined} disabled={undefined} />
                        <ActionButton content={"Valider"} size="large" onClick={handleChangeValidate} shape={undefined} />
                    </Flex>
                }
            >
                <Form>
                    {props.change ?
                        <>
                            <Popconfirm
                                title="Desactiver l'interlocuteur ?"
                                onConfirm={handleDesactivateInterlocuteur}
                                okText="Oui"
                                cancelText="Non"
                            >
                                <DangerButton content="Desactiver" onClick={undefined} disabled={undefined} shape={undefined} size={undefined}/>
                            </Popconfirm>
                            <br />
                            <br />
                            <Divider />
                            <br />
                        </>
                        : undefined
                    }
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
                </Form>
            </Drawer>
        </>
    );
});
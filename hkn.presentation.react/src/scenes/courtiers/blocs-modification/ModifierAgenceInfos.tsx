/* eslint-disable react-refresh/only-export-components */
import { DeleteOutlined, EditOutlined, HomeOutlined, MinusOutlined, PlusOutlined } from "@ant-design/icons";
import { Divider, Drawer, Flex, Form, Input, List, message, Space } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import BoutonAction from "../../../composants/commun/BoutonAction";
import { BoutonShapeEnum, BoutonSizeEnum } from "../../../composants/commun/BoutonEnum";
import BoutonNeutre from "../../../composants/commun/BoutonNeutre";
import BoutonPopup from "../../../composants/commun/BoutonPopup";
import DropdownSelect from "../../../composants/commun/DropdownSelect";
import ItemListInvisibleActions from "../../../composants/commun/ItemListInvisibleActions";
import ReturnDiv from "../../../composants/commun/ReturnDiv";
import { Agence, ModifierAgenceCommand } from "../../../services/models/courtiers/agences/Agence";
import { AgenceCoordonneesPostales, AjouterAgenceCoordonneesPostalesCommand, FiltrerAgenceCoordonneesPostalesCommand, ModifierAgenceCoordonneesPostalesCommand } from "../../../services/models/courtiers/agences/AgenceCoordonneesPostales";
import { AgenceStatutEnum } from "../../../services/models/courtiers/agences/AgenceStatutEnum";
import { CoordonneesPostalesTypeEnum, coordonneesPostalesTypeItems } from "../../../services/models/courtiers/common/CoordonneesPostalesTypeEnum";
import { Interlocuteur, EchangerRepresentantLegalCommand } from "../../../services/models/courtiers/interlocuteurs/Interlocuteur";
import { useStore } from "../../../services/stores/Store";

interface IMyProps {
    agenceId: string,
    agence: Agence | undefined, setAgence: (arg0: Agence) => void,
    statut: string | AgenceStatutEnum | undefined, setStatut: (arg0: string | undefined) => void,
    raisonSociale: string | undefined, setRaisonSociale: (arg0: string | undefined) => void,
    nomCommercial: string | undefined, setNomCommercial: (arg0: string | undefined) => void,
    capitalSocial: number | undefined, setCapitalSocial: (arg0: number | undefined) => void,
    rcs: string | undefined, setRcs: (arg0: string | undefined) => void,
    interlocuteursNoms: { label: string; value: string; }[],
    representantLegal: Interlocuteur | undefined, setRepresentantLegal: (arg0: Interlocuteur | undefined) => void,
    coordonneesPostales: AgenceCoordonneesPostales[] | undefined, setCoordonneesPostales: (arg0: AgenceCoordonneesPostales[]) => void,
    change: boolean, setChange: (arg0: boolean) => void, 
}

export default observer(function ModifierAgenceInfos(props: IMyProps) {
    const { agenceStore, agenceCoordonneesPostalesStore, interlocuteurStore } = useStore();
    const { modifierAgenceFeature, recupererAgenceFeature, suspendreAgenceFeature, fermerAgenceFeature, radierAgenceFeature, activerAgenceFeature } = agenceStore;
    const { modifierAgenceCoordonneesPostalesFeature, ajouterAgenceCoordonneesPostalesFeature, filtrerAgenceCoordonneesPostalesFeature, supprimerAgenceCoordonneesPostalesFeature } = agenceCoordonneesPostalesStore;
    const { echangerRepresentantLegalFeature } = interlocuteurStore;

    const [selectedCoordonneesPostales, setSelectedCoordonneesPostales] = useState(props.coordonneesPostales?.find(elem => elem.type == CoordonneesPostalesTypeEnum.Defaut));
    const [adresseType, setAdresseType] = useState<CoordonneesPostalesTypeEnum | string>(CoordonneesPostalesTypeEnum.Defaut);
    const [numeroVoie, setNumeroVoie] = useState(props.coordonneesPostales?.find(elem => elem.type == CoordonneesPostalesTypeEnum.Defaut)?.numeroVoie);
    const [bis, setBis] = useState(props.coordonneesPostales?.find(elem => elem.type == CoordonneesPostalesTypeEnum.Defaut)?.bis);
    const [typeVoie, setTypeVoie] = useState(props.coordonneesPostales?.find(elem => elem.type == CoordonneesPostalesTypeEnum.Defaut)?.typeVoie);
    const [libelleVoie, setLibelleVoie] = useState(props.coordonneesPostales?.find(elem => elem.type == CoordonneesPostalesTypeEnum.Defaut)?.libelleVoie);
    const [complementAdresse, setComplementAdresse] = useState(props.coordonneesPostales?.find(elem => elem.type == CoordonneesPostalesTypeEnum.Defaut)?.complementAdresse);
    const [cedex, setCedex] = useState(props.coordonneesPostales?.find(elem => elem.type == CoordonneesPostalesTypeEnum.Defaut)?.cedex);
    const [codePostal, setCodePostal] = useState(props.coordonneesPostales?.find(elem => elem.type == CoordonneesPostalesTypeEnum.Defaut)?.codePostal);
    const [codeCommune, setCodeCommune] = useState(props.coordonneesPostales?.find(elem => elem.type == CoordonneesPostalesTypeEnum.Defaut)?.codeCommune);
    const [libelleCommune, setLibelleCommune] = useState(props.coordonneesPostales?.find(elem => elem.type == CoordonneesPostalesTypeEnum.Defaut)?.libelleCommune);
    const [codePaysEtranger, setCodePaysEtranger] = useState(props.coordonneesPostales?.find(elem => elem.type == CoordonneesPostalesTypeEnum.Defaut)?.codePaysEtranger);
    const [representantLegal, setRepresentantLegal] = useState({ label: props.representantLegal?.nomPrenom, value: props.representantLegal?.id });

    const [modifierAdresse, setModifierAdresse] = useState(false);
    const [ajouterAdresse, setAjouterAdresse] = useState(false);

    const handleRepresentantLegalMenuClick = (e: string) => {
        const int = props.interlocuteursNoms?.filter(elem => elem.value == e)[0];
        setRepresentantLegal(int);
        message.info('Vous avez selectionne le type ' + int?.label);
        
    };

    const handleRaisonSocialeChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setRaisonSociale(event.currentTarget.value);
    }

    const handleNomCommercialChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setNomCommercial(event.currentTarget.value);
    }

    const handleCapitalChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setCapitalSocial(Number(event.currentTarget.value));
    }

    const handleRcsChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setRcs(event.currentTarget.value);
    }

    const handleTypeAdresseClick = (e: string) => {
        setAdresseType(e);
    };

    const handleNumeroVoieChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        setNumeroVoie(Number(event.currentTarget.value));
    }

    const handleBisChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        setBis(event.currentTarget.value);
    }

    const handleTypeVoieChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        setTypeVoie(event.currentTarget.value);
    }

    const handleLibelleVoieChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        setLibelleVoie(event.currentTarget.value);
    }

    const handleComplementAdresseChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        setComplementAdresse(event.currentTarget.value);
    }

    const handleCedexChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        setCedex(event.currentTarget.value);
    }

    const handleCodePostalChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        setCodePostal(event.currentTarget.value);
    }

    const handleCodeCommuneChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        setCodeCommune(event.currentTarget.value);
    }

    const handleLibelleCommuneChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        setLibelleCommune(event.currentTarget.value);
    }

    const handleCodePaysEtrangerChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        setCodePaysEtranger(event.currentTarget.value);
    }

    const modifierAgence = () => {
        const newAgence = new Agence(props.agence);
        newAgence.statut = props.statut;
        newAgence.raisonSociale = props.raisonSociale;
        newAgence.nomCommercial = props.nomCommercial;
        newAgence.capitalSocial = props.capitalSocial;
        newAgence.rcs = props.rcs;

        const command = new ModifierAgenceCommand();
        command.agence = newAgence;
        modifierAgenceFeature(command)
            .then(() => {
                message.info('Agence mise a jour');
                recupererAgenceFeature(props.agenceId)
                    .then(() => {
                        props.setAgence(agenceStore.Agence!);
                        props.setChange(false);
                    })
            });
    }

    const echangerRepresentantLegal = () => {
        const command = new EchangerRepresentantLegalCommand();
        command.ancienRepresentantLegalId = props.representantLegal?.id;
        command.nouveauRepresentantLegalId = representantLegal?.value;


        const newRepresentantLegal = echangerRepresentantLegalFeature(props.agenceId, command)
            .then(() => {
                message.info('Interlocuteur mise a jour');
                return interlocuteurStore.Interlocuteur;
            });

        return newRepresentantLegal;
    }

    const handleChangeValidate = () => {
        if (props.agence?.statut != props.statut || props.agence?.raisonSociale != props.raisonSociale || props.agence?.nomCommercial != props.nomCommercial ||
            props.agence?.capitalSocial != props.capitalSocial || props.agence?.rcs != props.rcs)
        {
            modifierAgence();
        }

        if (representantLegal?.value != props.representantLegal?.id) {
            echangerRepresentantLegal()
                .then(representant => {
                    props.setRepresentantLegal(representant);
                });
        }

        props.setChange(false);
    };

    const handleCancel = () => {
        props.setChange(false);
        props.setRaisonSociale(props.agence?.raisonSociale);
        props.setNomCommercial(props.agence?.nomCommercial);
        props.setCapitalSocial(props.agence?.capitalSocial);
        props.setRcs(props.agence?.rcs);
        setRepresentantLegal({ label: props.representantLegal?.nomPrenom, value: props.representantLegal?.id });
    };

    const handleSuspendreValidate = () => {
        suspendreAgenceFeature(props.agenceId)
            .then(() => {
                message.info('Agence mise a jour');
                recupererAgenceFeature(props.agenceId)
                    .then(() => {
                        props.setAgence(agenceStore.Agence!);
                        props.setChange(false);
                    })
            });
    }

    const handleFermerValidate = () => {
        fermerAgenceFeature(props.agenceId)
            .then(() => {
                message.info('Agence mise a jour');
                recupererAgenceFeature(props.agenceId)
                    .then(() => {
                        props.setAgence(agenceStore.Agence!);
                        props.setChange(false);
                    })
            });
    }

    const handleRadierValidate = () => {
        radierAgenceFeature(props.agenceId)
            .then(() => {
                message.info('Agence mise a jour');
                recupererAgenceFeature(props.agenceId)
                    .then(() => {
                        props.setAgence(agenceStore.Agence!);
                        props.setChange(false);
                    })
            }); 
    }

    const handleActiverValidate = () => {
        activerAgenceFeature(props.agenceId)
            .then(() => {
                message.info('Agence mise a jour');
                recupererAgenceFeature(props.agenceId)
                    .then(() => {
                        props.setAgence(agenceStore.Agence!);
                        props.setChange(false);
                    })
            });
    }


    // Coordonnées postales

    const handleAjouterAdresse = () => {
        setNumeroVoie(undefined);
        setBis(undefined);
        setTypeVoie(undefined);
        setLibelleVoie(undefined);
        setComplementAdresse(undefined);
        setCedex(undefined);
        setCodePostal(undefined);
        setCodeCommune(undefined);
        setLibelleCommune(undefined);
        setCodePaysEtranger(undefined);
        setAdresseType(CoordonneesPostalesTypeEnum.Affichage);
        setAjouterAdresse(true);
    }

    const handleAjouterCoordonneesPostales = () => {
        const command = new AjouterAgenceCoordonneesPostalesCommand();
        command.agenceId = props.agenceId;
        command.numeroVoie = numeroVoie;
        command.type = adresseType;
        command.bis = bis;
        command.typeVoie = typeVoie;
        command.libelleVoie = libelleVoie;
        command.complementAdresse = complementAdresse;
        command.cedex = cedex;
        command.codePostal = codePostal;
        command.codeCommune = codeCommune;
        command.libelleCommune = libelleCommune;
        command.codePaysEtranger = codePaysEtranger;
        command.adresse = numeroVoie + " "
                        + (bis != undefined ? bis : "") + " "
                        + typeVoie + " "
                        + libelleVoie + ", "
                        + (complementAdresse != undefined && complementAdresse != "" ? complementAdresse + "," : "")
                        + " " + (cedex != undefined ? cedex : "")
                        + " " + codePostal
                        + " " + codeCommune;

        const newCoordonneesPostales = ajouterAgenceCoordonneesPostalesFeature(props.agenceId, command)
            .then(() => {
                message.info('Coordonnees Postales ajoutees');

                const coordonneesFiltre = new FiltrerAgenceCoordonneesPostalesCommand();
                coordonneesFiltre.agenceId = props.agenceId;
                coordonneesFiltre.inclureSupprime = false;
                coordonneesFiltre.inclureNonActif = false;
                return filtrerAgenceCoordonneesPostalesFeature(props.agenceId, coordonneesFiltre)
                    .then(() => {
                        props.setCoordonneesPostales(agenceCoordonneesPostalesStore.AgencesCoordonneesPostales!);
                        setAjouterAdresse(false);
                    })
            });
        return newCoordonneesPostales;
    }

    const handleModifierAdresse = (item: AgenceCoordonneesPostales) => {
        setNumeroVoie(item?.numeroVoie);
        setBis(item?.bis);
        setTypeVoie(item?.typeVoie);
        setLibelleVoie(item?.libelleVoie);
        setComplementAdresse(item?.complementAdresse);
        setCedex(item?.cedex);
        setCodePostal(item?.codePostal);
        setCodeCommune(item?.codeCommune);
        setLibelleCommune(item?.libelleCommune);
        setCodePaysEtranger(item?.codePaysEtranger);
        setAdresseType(item?.type);
        setSelectedCoordonneesPostales(item);
        setModifierAdresse(true);
    }

    const handleModifierCoordonneesPostales = () => {
        const newCoordonneesPostales = new AgenceCoordonneesPostales(selectedCoordonneesPostales);
        newCoordonneesPostales.numeroVoie = numeroVoie;
        newCoordonneesPostales.type = adresseType;
        newCoordonneesPostales.bis = bis;
        newCoordonneesPostales.typeVoie = typeVoie;
        newCoordonneesPostales.libelleVoie = libelleVoie;
        newCoordonneesPostales.complementAdresse = complementAdresse;
        newCoordonneesPostales.cedex = cedex;
        newCoordonneesPostales.codePostal = codePostal;
        newCoordonneesPostales.codeCommune = codeCommune;
        newCoordonneesPostales.libelleCommune = libelleCommune;
        newCoordonneesPostales.codePaysEtranger = codePaysEtranger;
        newCoordonneesPostales.adresse = numeroVoie + " "
                                        + (bis != undefined ? bis : "") + " "
                                        + typeVoie + " "
                                        + libelleVoie + ", "
                                        + (complementAdresse != undefined && complementAdresse != "" ? complementAdresse + "," : "")
                                        + " " + (cedex != undefined ? cedex : "")
                                        + " " + codePostal
                                        + " " + codeCommune;
        const command = new ModifierAgenceCoordonneesPostalesCommand();
        command.coordonneesPostales = newCoordonneesPostales;

        const coordonnees = modifierAgenceCoordonneesPostalesFeature(props.agenceId, command)
            .then(() => {
                message.info('Coordonnees Postales mise a jour');

                const coordonneesFiltre = new FiltrerAgenceCoordonneesPostalesCommand();
                coordonneesFiltre.agenceId = props.agenceId;
                coordonneesFiltre.inclureSupprime = false;
                coordonneesFiltre.inclureNonActif = false;
                return filtrerAgenceCoordonneesPostalesFeature(props.agenceId, coordonneesFiltre)
                    .then(() => {
                        props.setCoordonneesPostales(agenceCoordonneesPostalesStore.AgencesCoordonneesPostales!);
                        setModifierAdresse(false);
                    })
            });

        return coordonnees;
    }

    const handleDefinirAdresseParDefaut = (item: AgenceCoordonneesPostales) => {
        const ancienneAdresse = props.coordonneesPostales?.find(elem => elem.type == CoordonneesPostalesTypeEnum.Defaut);
        if (ancienneAdresse != undefined) {
            ancienneAdresse.type = CoordonneesPostalesTypeEnum.Affichage;
            const command = new ModifierAgenceCoordonneesPostalesCommand();
            command.coordonneesPostales = ancienneAdresse;
            modifierAgenceCoordonneesPostalesFeature(props.agenceId, command)
                .then(() => {
                    message.info('Coordonnees Postales mise a jour');

                    const coordonneesFiltre = new FiltrerAgenceCoordonneesPostalesCommand();
                    coordonneesFiltre.agenceId = props.agenceId;
                    coordonneesFiltre.inclureSupprime = false;
                    coordonneesFiltre.inclureNonActif = false;
                    return filtrerAgenceCoordonneesPostalesFeature(props.agenceId, coordonneesFiltre)
                        .then(() => {
                            props.setCoordonneesPostales(agenceCoordonneesPostalesStore.AgencesCoordonneesPostales!);
                            setModifierAdresse(false);
                        })
            });
        }
        const nouvelleAdresse = item;
        if (nouvelleAdresse != undefined) {
            nouvelleAdresse.type = CoordonneesPostalesTypeEnum.Defaut;
            const command = new ModifierAgenceCoordonneesPostalesCommand();
            command.coordonneesPostales = nouvelleAdresse;
            modifierAgenceCoordonneesPostalesFeature(props.agenceId, command)
                .then(() => {
                    message.info('Coordonnees Postales mise a jour');

                    const coordonneesFiltre = new FiltrerAgenceCoordonneesPostalesCommand();
                    coordonneesFiltre.agenceId = props.agenceId;
                    coordonneesFiltre.inclureSupprime = false;
                    coordonneesFiltre.inclureNonActif = false;
                    return filtrerAgenceCoordonneesPostalesFeature(props.agenceId, coordonneesFiltre)
                        .then(() => {
                            props.setCoordonneesPostales(agenceCoordonneesPostalesStore.AgencesCoordonneesPostales!);
                            setModifierAdresse(false);
                        })
                });
        }
    }
    
    const handleSupprimerCoordonneesPostales = (corrdonnees: AgenceCoordonneesPostales) => {
        supprimerAgenceCoordonneesPostalesFeature(props.agenceId, corrdonnees.id)
            .then(() => {
                const coordonneesFiltre = new FiltrerAgenceCoordonneesPostalesCommand();
                coordonneesFiltre.agenceId = props.agenceId;
                coordonneesFiltre.inclureSupprime = false;
                coordonneesFiltre.inclureNonActif = false;
                return filtrerAgenceCoordonneesPostalesFeature(props.agenceId, coordonneesFiltre)
                    .then(() => {
                        props.setCoordonneesPostales(agenceCoordonneesPostalesStore.AgencesCoordonneesPostales!);
                    })
            })
    }

    return (
        <ReturnDiv
            content={
                <Drawer
                    title={props.change ? "Modifier informations generales" : undefined}
                    placement="right"
                    onClose={handleCancel}
                    open={props.change}
                    closable={false}
                    width={"35%"}
                    footer={
                        <Flex justify="space-between">
                            <BoutonNeutre shape={BoutonShapeEnum.default} size={BoutonSizeEnum.large} content="Annuler" onClick={handleCancel} />
                            <BoutonAction shape={BoutonShapeEnum.default} size={BoutonSizeEnum.large} content="Valider" onClick={handleChangeValidate} />
                        </Flex>
                    }
                >
                    <Form>
                        <Flex gap="middle">
                            {props.agence?.statut == AgenceStatutEnum.Actif || props.agence?.statut == AgenceStatutEnum.Inscrit
                                ? <BoutonPopup
                                    texte="Suspendre l'agence ?"
                                    shape={BoutonShapeEnum.default}
                                    size={BoutonSizeEnum.large}
                                    content="Suspendre"
                                    onClick={handleSuspendreValidate}
                                />
                                : undefined
                            }
                            {props.agence?.statut == AgenceStatutEnum.Actif || props.agence?.statut == AgenceStatutEnum.Inscrit || props.agence?.statut == AgenceStatutEnum.Suspendu
                                ? <BoutonPopup
                                    texte="Fermer l'agence ?"
                                    shape={BoutonShapeEnum.default}
                                    size={BoutonSizeEnum.large}
                                    content="Fermer"
                                    onClick={handleFermerValidate}
                                />
                                : undefined
                            }
                            {props.agence?.statut == AgenceStatutEnum.Actif || props.agence?.statut == AgenceStatutEnum.Inscrit || props.agence?.statut == AgenceStatutEnum.Suspendu || props.agence?.statut == AgenceStatutEnum.Ferme
                                ? <BoutonPopup
                                    texte="Radier l'agence ?"
                                    shape={BoutonShapeEnum.default}
                                    size={BoutonSizeEnum.large}
                                    content="Radier"
                                    onClick={handleRadierValidate}
                                />
                                : undefined
                            }
                            {props.agence?.statut == AgenceStatutEnum.Inscrit
                                ? <BoutonPopup
                                    texte="Activer l'agence ?"
                                    shape={BoutonShapeEnum.default}
                                    size={BoutonSizeEnum.large}
                                    content="Activer"
                                    onClick={handleActiverValidate}
                                />
                                : undefined
                            }
                            {props.agence?.statut == AgenceStatutEnum.Suspendu || props.agence?.statut == AgenceStatutEnum.Ferme
                                ? <BoutonPopup
                                    texte="Reactiver l'agence ?"
                                    shape={BoutonShapeEnum.default}
                                    size={BoutonSizeEnum.large}
                                    content="Reactiver"
                                    onClick={handleActiverValidate}
                                />
                                : undefined
                            }
                        </Flex>
                        <Divider />

                        <Form.Item>
                            <DropdownSelect
                                element={representantLegal}
                                value={representantLegal.value}
                                items={props.interlocuteursNoms}
                                onclick={handleRepresentantLegalMenuClick}
                            />
                        </Form.Item>
                        <Form.Item>
                            <Input placeholder="Raison Sociale" showCount maxLength={200} onChange={handleRaisonSocialeChange} value={props.raisonSociale} />
                        </Form.Item>
                        <Form.Item>
                            <Input placeholder="Nom Commercial" showCount maxLength={200} onChange={handleNomCommercialChange} value={props.nomCommercial} />
                        </Form.Item>
                        <Form.Item>
                            <Input placeholder="Capital" showCount maxLength={100} onChange={handleCapitalChange} value={props.capitalSocial} />
                        </Form.Item>
                        <Form.Item>
                            <Input placeholder="RCS" showCount maxLength={100} onChange={handleRcsChange} value={props.rcs} />
                        </Form.Item>
                        <Divider />

                        <div style={{ float: "right" }}>
                            <BoutonAction shape={BoutonShapeEnum.round} size={BoutonSizeEnum.default} content={ajouterAdresse ? <MinusOutlined /> : <PlusOutlined />} onClick={handleAjouterAdresse} />
                        </div>
                        <br /><br />

                        <div>
                            <List
                                size="small"
                                dataSource={props.coordonneesPostales}
                                renderItem={(item: AgenceCoordonneesPostales) => (
                                    <ItemListInvisibleActions
                                        key={item.id}
                                        avatar={undefined}
                                        titre={undefined}
                                        description={<p style={{ color: "black" }} >{item.type != CoordonneesPostalesTypeEnum.Defaut ? item.adresse : <b>{item.adresse}</b>}</p>}
                                        action={
                                            <Space direction="horizontal" style={{ justifyContent: 'space-between', alignItems: "baseline" }}>
                                                <>
                                                    {item.type != CoordonneesPostalesTypeEnum.Defaut ?
                                                        <BoutonNeutre shape={BoutonShapeEnum.circle} size={BoutonSizeEnum.default} content={<HomeOutlined />} onClick={() => handleDefinirAdresseParDefaut(item)} />
                                                        : undefined
                                                    }
                                                    <BoutonAction shape={BoutonShapeEnum.circle} size={BoutonSizeEnum.default} content={<EditOutlined />} onClick={() => handleModifierAdresse(item)} />
                                                    <BoutonPopup
                                                        texte="Supprimer l'adresse ?"
                                                        shape={BoutonShapeEnum.circle}
                                                        size={BoutonSizeEnum.default}
                                                        content={<DeleteOutlined />}
                                                        disabled={item.type == CoordonneesPostalesTypeEnum.Defaut}
                                                        onClick={() => handleSupprimerCoordonneesPostales(item)}
                                                    />
                                                </>
                                            </Space>
                                        }
                                    />
                                )}
                            />
                        </div>

                        <Drawer
                            title={modifierAdresse ? "Modifier adresse" : ajouterAdresse ? "Ajouter nouvelle adresse" : undefined}
                            placement="right"
                            onClose={() => { setModifierAdresse(false); setAjouterAdresse(false) }}
                            open={modifierAdresse || ajouterAdresse}
                            closable={false}
                            width={"30%"}
                            footer={
                                <Flex justify="space-between">
                                    <BoutonNeutre shape={BoutonShapeEnum.default} size={BoutonSizeEnum.large} content="Annuler" onClick={() => { setModifierAdresse(false); setAjouterAdresse(false) }} />
                                    <BoutonAction shape={BoutonShapeEnum.default} size={BoutonSizeEnum.large} content="Valider" onClick={() => modifierAdresse ? handleModifierCoordonneesPostales() : ajouterAdresse ? handleAjouterCoordonneesPostales() : undefined} />
                                </Flex>
                            }
                        >
                            <Form.Item>
                                <DropdownSelect
                                    element={adresseType}
                                    value={adresseType}
                                    items={coordonneesPostalesTypeItems}
                                    onclick={handleTypeAdresseClick}
                                />
                            </Form.Item>

                            <Space>
                                <Form.Item>
                                    <Input placeholder="Numero voie" maxLength={10} onChange={handleNumeroVoieChange} value={numeroVoie} />
                                </Form.Item>
                                <Form.Item>
                                    <Input placeholder="Bis" showCount maxLength={3} onChange={handleBisChange} value={bis} />
                                </Form.Item>
                                <Form.Item>
                                    <Input placeholder="Type voie" maxLength={200} onChange={handleTypeVoieChange} value={typeVoie} />
                                </Form.Item>
                                <Form.Item>
                                    <Input placeholder="Libelle voie" showCount maxLength={200} onChange={handleLibelleVoieChange} value={libelleVoie} />
                                </Form.Item>
                            </Space>

                            <Form.Item>
                                <Input placeholder="Complement adresse" showCount maxLength={200} onChange={handleComplementAdresseChange} value={complementAdresse} />
                            </Form.Item>

                            <Space>
                                <Form.Item>
                                    <Input placeholder="Cedex" maxLength={200} onChange={handleCedexChange} value={cedex} />
                                </Form.Item>
                                <Form.Item>
                                    <Input placeholder="Code postal" maxLength={10} onChange={handleCodePostalChange} value={codePostal} />
                                </Form.Item>
                                <Form.Item>
                                    <Input placeholder="Code commune" maxLength={10} onChange={handleCodeCommuneChange} value={codeCommune} />
                                </Form.Item>
                                <Form.Item>
                                    <Input placeholder="Libelle commune" maxLength={200} onChange={handleLibelleCommuneChange} value={libelleCommune} />
                                </Form.Item>
                            </Space>

                            <Form.Item>
                                <Input placeholder="Code pays etranger" maxLength={10} style={{ width: "49%" }} onChange={handleCodePaysEtrangerChange} value={codePaysEtranger} />
                            </Form.Item>
                        </Drawer>
                    </Form>
                </Drawer>
            }
        />
    );
});
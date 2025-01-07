/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, CloseOutlined, EditOutlined, HomeOutlined } from "@ant-design/icons";
import { Button, Drawer, Flex, Form, Input, List, message, Popconfirm, Space, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { SetStateAction, useState } from "react";
import { Agence, ModifierAgenceCommand } from "../../app/models/courtiers/agences/Agence";
import { useStore } from "../../app/stores/Store";
import DropdownSelect from "../composants/DropdownSelect";
import { AgenceCoordonneesPostales, AjouterAgenceCoordonneesPostalesCommand, ModifierAgenceCoordonneesPostalesCommand } from "../../app/models/courtiers/agences/AgenceCoordonneesPostales";
import { CoordonneesPostalesType } from "../../app/models/courtiers/common/CoordonneesPostalesType";
import { EchangerRepresentantLegalCommand } from "../../app/models/courtiers/interlocuteurs/Interlocuteur";
import TimerButton from "../composants/TimerButton";


interface IMyProps {
    majRender: (agence: Agence) => void, agenceId: string, change: boolean, setChange, agence: Agence, interlocuteursNoms,
    representantLegal, setRepresentantLegal, statut, setStatut, raisonSociale, setRaisonSociale, nomCommercial, setNomCommercial,
    capitalSocial, setCapitalSocial, rcs, setRcs, coordonneesPostales: AgenceCoordonneesPostales[], setCoordonneesPostales
}
export default observer(function ModifierAgenceInfos(props: IMyProps) {
    const { agenceStore, agenceCoordonneesPostalesStore, interlocuteurStore } = useStore();
    const { modifierAgenceFeature, recupererAgenceFeature, suspendreAgenceFeature, fermerAgenceFeature, radierAgenceFeature, activerAgenceFeature } = agenceStore;
    const { modifierAgenceCoordonneesPostalesFeature, ajouterAgenceCoordonneesPostalesFeature, filtrerAgenceCoordonneesPostalesFeature, supprimerAgenceCoordonneesPostalesFeature } = agenceCoordonneesPostalesStore;
    const { echangerRepresentantLegalFeature } = interlocuteurStore;
    const [modifierAdresse, setModifierAdresse] = useState(false);
    const [modifierStatut, setModifierStatut] = useState(true);

    const [numeroVoie, setNumeroVoie] = useState(props.coordonneesPostales?.find(elem => elem.type == "Defaut")?.numeroVoie);
    const [bis, setBis] = useState(props.coordonneesPostales?.find(elem => elem.type == "Defaut")?.bis);
    const [typeVoie, setTypeVoie] = useState(props.coordonneesPostales?.find(elem => elem.type == "Defaut")?.typeVoie);
    const [libelleVoie, setLibelleVoie] = useState(props.coordonneesPostales?.find(elem => elem.type == "Defaut")?.libelleVoie);
    const [complementAdresse, setComplementAdresse] = useState(props.coordonneesPostales?.find(elem => elem.type == "Defaut")?.complementAdresse);
    const [cedex, setCedex] = useState(props.coordonneesPostales?.find(elem => elem.type == "Defaut")?.cedex);
    const [codePostal, setCodePostal] = useState(props.coordonneesPostales?.find(elem => elem.type == "Defaut")?.codePostal);
    const [codeCommune, setCodeCommune] = useState(props.coordonneesPostales?.find(elem => elem.type == "Defaut")?.codeCommune);
    const [libelleCommune, setLibelleCommune] = useState(props.coordonneesPostales?.find(elem => elem.type == "Defaut")?.libelleCommune);
    const [codePaysEtranger, setCodePaysEtranger] = useState(props.coordonneesPostales?.find(elem => elem.type == "Defaut")?.codePaysEtranger);
    const [representantLegal, setRepresentantLegal] = useState({ label: props.representantLegal?.nom + " " + props.representantLegal?.prenom, value: props.representantLegal?.id });


    const handleRepresentantLegalMenuClick = (e: { key: SetStateAction<string>; }) => {
        const int = props.interlocuteursNoms?.find(elem => elem.value == e);
        setRepresentantLegal(int);
        message.info('Vous avez selectionne le type ' + int.label);
        
    };

    const handleRaisonSocialeChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setRaisonSociale(event.currentTarget.value);
    }

    const handleNomCommercialChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setNomCommercial(event.currentTarget.value);
    }

    const handleCapitalChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setCapitalSocial(event.currentTarget.value);
    }

    const handleRcsChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setRcs(event.currentTarget.value);
    }

    const handleNumeroVoieChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        setNumeroVoie(event.currentTarget.value);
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

    const handleCancel = () => {
        props.setChange(false);
        props.setRaisonSociale(props.agence?.raisonSociale);
        props.setNomCommercial(props.agence?.nomCommercial);
        props.setCapitalSocial(props.agence?.capitalSocial);
        props.setRcs(props.agence?.rcs);
        setNumeroVoie(props.coordonneesPostales?.numeroVoie);
        setBis(props.coordonneesPostales?.bis);
        setTypeVoie(props.coordonneesPostales?.typeVoie);
        setLibelleVoie(props.coordonneesPostales?.libelleVoie);
        setComplementAdresse(props.coordonneesPostales?.complementAdresse);
        setCedex(props.coordonneesPostales?.cedex);
        setCodePostal(props.coordonneesPostales?.codePostal);
        setCodeCommune(props.coordonneesPostales?.codeCommune);
        setLibelleCommune(props.coordonneesPostales?.libelleCommune);
        setCodePaysEtranger(props.coordonneesPostales?.codePaysEtranger);
        setRepresentantLegal({ label: props.representantLegal?.nom + " " + props.representantLegal?.prenom, value: props.representantLegal?.id });    
    };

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
                props.majRender(agenceStore.Agence!);
                props.setChange(false);
            })
        });
    }

    const ajouterCoordonneesPostales = () => {
        const command = new AjouterAgenceCoordonneesPostalesCommand();
        command.agenceId = props.agenceId;
        command.numeroVoie = numeroVoie;
        command.type = CoordonneesPostalesType.Defaut;
        command.bis = bis;
        command.typeVoie = typeVoie;
        command.libelleVoie = libelleVoie;
        command.complementAdresse = complementAdresse;
        command.cedex = cedex;
        command.codePostal = codePostal;
        command.codeCommune = codeCommune;
        command.libelleCommune = libelleCommune;
        command.codePaysEtranger = codePaysEtranger;
        command.adresse = numeroVoie + " " + bis + " " + typeVoie + " " + libelleVoie + " " + complementAdresse + " " + cedex + " " + codePostal;

        const newCoordonneesPostales = ajouterAgenceCoordonneesPostalesFeature(props.agenceId, command)
            .then(() => {
                message.info('Coordonnees Postales mise a jour');
                return filtrerAgenceCoordonneesPostalesFeature(props.agenceId, "AgenceId=" + props.agenceId + "&Type=Defaut")
                    .then(() => {
                        if (agenceCoordonneesPostalesStore.AgencesCoordonneesPostales != undefined && agenceCoordonneesPostalesStore.AgencesCoordonneesPostales.length > 0)
                            return agenceCoordonneesPostalesStore.AgencesCoordonneesPostales[0];
                        else
                            return undefined;
                    })
            });
        return newCoordonneesPostales;
    }

    const modifierCoordonneesPostales = () => {
        const newCoordonneesPostales = new AgenceCoordonneesPostales(props.coordonneesPostales);
        newCoordonneesPostales.numeroVoie = numeroVoie;
        newCoordonneesPostales.bis = bis;
        newCoordonneesPostales.typeVoie = typeVoie;
        newCoordonneesPostales.libelleVoie = libelleVoie;
        newCoordonneesPostales.complementAdresse = complementAdresse;
        newCoordonneesPostales.cedex = cedex;
        newCoordonneesPostales.codePostal = codePostal;
        newCoordonneesPostales.codeCommune = codeCommune;
        newCoordonneesPostales.libelleCommune = libelleCommune;
        newCoordonneesPostales.codePaysEtranger = codePaysEtranger;
        newCoordonneesPostales.adresse = numeroVoie + " " + bis + " " + typeVoie + " " + libelleVoie + " " + complementAdresse + " " + cedex + " " + codePostal;
        const command = new ModifierAgenceCoordonneesPostalesCommand();
        command.coordonneesPostales = newCoordonneesPostales;

        const coordonnees = modifierAgenceCoordonneesPostalesFeature(props.agenceId, command)
            .then(() => {
                message.info('Coordonnees Postales mise a jour');
                return filtrerAgenceCoordonneesPostalesFeature(props.agenceId, "AgenceId=" + props.agenceId + "&Type=Defaut")
                    .then(() => {
                        if (agenceCoordonneesPostalesStore.AgencesCoordonneesPostales != undefined && agenceCoordonneesPostalesStore.AgencesCoordonneesPostales.length > 0)
                            return agenceCoordonneesPostalesStore.AgencesCoordonneesPostales[0];
                        else
                            return undefined;
                    })
            });

        return coordonnees;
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
        if (props.agence.statut != props.statut || props.agence.raisonSociale != props.raisonSociale || props.agence.nomCommercial != props.nomCommercial ||
            props.agence.capitalSocial != props.capitalSocial || props.agence.rcs != props.rcs)
        {
            modifierAgence();
        }

        if (representantLegal?.value != props.representantLegal?.id) {
            echangerRepresentantLegal()
            .then(representant => {
                props.setRepresentantLegal(representant);
            });
        }

        if (props.coordonneesPostales == undefined) {
            ajouterCoordonneesPostales()
            .then(newCoordonnees => {
                props.setCoordonneesPostales(newCoordonnees);
            })
        }
        else if (props.coordonneesPostales.numeroVoie != numeroVoie || props.coordonneesPostales.bis != bis || props.coordonneesPostales.typeVoie != typeVoie ||
            props.coordonneesPostales.libelleVoie != libelleVoie || props.coordonneesPostales.complementAdresse != complementAdresse ||
            props.coordonneesPostales.cedex != cedex || props.coordonneesPostales.codePostal != codePostal || props.coordonneesPostales.codeCommune != codeCommune ||
            props.coordonneesPostales.libelleCommune != libelleCommune || props.coordonneesPostales.codePaysEtranger != codePaysEtranger)
        {
            modifierCoordonneesPostales()
            .then(newCoordonnees => {
                props.setCoordonneesPostales(newCoordonnees);
            })
        }
        props.setChange(false);
    };

    const handleSuspendreValidate = () => {
        suspendreAgenceFeature(props.agenceId)
        .then(() => {
            message.info('Agence mise a jour');
            recupererAgenceFeature(props.agenceId)
            .then(() => {
                props.majRender(agenceStore.Agence!);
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
                props.majRender(agenceStore.Agence!);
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
                props.majRender(agenceStore.Agence!);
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
                props.majRender(agenceStore.Agence!);
                props.setChange(false);
            })
        });
    }

    const handleModifierAdresse = (item) => {
        setNumeroVoie(item?.numeroVoie);
        setBis(item.bis);
        setTypeVoie(item?.typeVoie);
        setLibelleVoie(item?.libelleVoie);
        setComplementAdresse(item?.complementAdresse);
        setCedex(item?.cedex);
        setCodePostal(item?.codePostal);
        setCodeCommune(item?.codeCommune);
        setLibelleCommune(item?.libelleCommune);
        setCodePaysEtranger(item?.codePaysEtranger);
        setModifierAdresse(true);
    }

    return (
        <>
            <Drawer
                title={props.change ? "Modifier informations generales" : undefined}
                placement="right"
                onClose={handleCancel}
                open={props.change}
                closable={false}
                width={600}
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
                        <DropdownSelect element={representantLegal} value={representantLegal.value} items={props.interlocuteursNoms} onclick={handleRepresentantLegalMenuClick} />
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
                    <Flex gap="middle">
                        {props.agence.statut == "Actif" || props.agence.statut == "Inscrit"
                            ? <Popconfirm
                                title="Suspendre l'agence ?"
                                onConfirm={handleSuspendreValidate}
                                okText="Oui"
                                cancelText="Non"
                            >
                                <Button danger>Suspendre</Button>
                            </Popconfirm>
                            : undefined
                        }
                        {props.agence.statut == "Actif" || props.agence.statut == "Inscrit" || props.agence.statut == "Suspendu"
                            ? <Popconfirm
                                title="Fermer l'agence ?"
                                onConfirm={handleFermerValidate}
                                okText="Oui"
                                cancelText="Non"
                            >
                                <Button danger>Fermer</Button>
                            </Popconfirm>
                            : undefined
                        }
                        {props.agence.statut == "Actif" || props.agence.statut == "Inscrit" || props.agence.statut == "Suspendu" || props.agence.statut == "Ferme"
                            ? <Popconfirm
                                title="Radier l'agence ?"
                                onConfirm={handleRadierValidate}
                                okText="Oui"
                                cancelText="Non"
                            >
                                <Button danger>Radier</Button>
                            </Popconfirm>
                            : undefined
                        }
                        {props.agence.statut == "Inscrit" 
                            ? <Popconfirm
                                title="Radier l'agence ?"
                                onConfirm={handleActiverValidate}
                                okText="Oui"
                                cancelText="Non"
                            >
                                <Button success>Activer</Button>
                            </Popconfirm>
                            : undefined
                        }
                        {props.agence.statut == "Suspendu" || props.agence.statut == "Ferme"
                            ? <Popconfirm
                                title="Reactiver l'agence ?"
                                onConfirm={handleActiverValidate}
                                okText="Oui"
                                cancelText="Non"
                            >
                                <Button success>Reactiver</Button>
                            </Popconfirm>
                            : undefined
                        }
                        
                        
                    </Flex>
                    <br/>
                    <Form.Item>
                        <a onClick={() => setModifierAdresse(true)} style={{ position: "absolute", bottom: "15px" }}>Modifier l'adresse ...</a>
                    </Form.Item>
                    <List
                        size="small"
                        dataSource={props.coordonneesPostales}
                        renderItem={(item: AgenceCoordonneesPostales) => (
                            <List.Item
                                key={item.id}
                                actions={[
                                    <Space direction="horizontal" style={{ width: '100%', justifyContent: 'right', alignItems: "baseline" }}>
                                        {item.type != "Defaut" ? <Button shape="circle"><HomeOutlined /></Button> : undefined}
                                        <Button shape="circle" style={{ borderColor: "darkorange"}} onClick={() => handleModifierAdresse(item)}>
                                            <EditOutlined style={{ color: "darkorange" }} />
                                        </Button>
                                        <TimerButton timer={10} /*whileWaiting={setToDelete}*/ disabled={item.type == "Defaut"}
                                            onClick={() => 
                                                supprimerAgenceCoordonneesPostalesFeature(props.agenceId, item.id)
                                                .then(() => {
                                                    //filtrerAgenceEmailFeature(props.agenceId, "agenceId=" + props.agenceId + "&InclureNonActif=false")
                                                    //.then(() => {
                                                    //    majRender(agenceEmailStore.AgencesEmails!);
                                                    //    handleCancel();
                                                    //})
                                            })}
                                        />
                                    </Space>
                                ]}
                            >
                                <List.Item.Meta
                                    title={item.type == "Defaut" ? item.adresse : undefined}
                                />
                                {item.type != "Defaut" ? item.adresse : undefined}
                            </List.Item>
                        )}
                    />
                    <Drawer
                        title={props.change ? "Modifier informations generales" : undefined}
                        placement="right"
                        onClose={() => setModifierAdresse(false)}
                        open={modifierAdresse}
                        closable={false}
                        width={600}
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
                        <Flex justify="space-between">
                            <Form.Item>
                                <Input placeholder="Numero voie" style={{ width: "80px" }} maxLength={10} onChange={handleNumeroVoieChange} value={numeroVoie} />
                            </Form.Item>
                            <Form.Item>
                                <Input placeholder="Bis" style={{ width: "80px" }} showCount maxLength={3} onChange={handleBisChange} value={bis} />
                            </Form.Item>
                            <Form.Item>
                                <Input placeholder="Type voie" style={{ width: "150px" }} maxLength={200} onChange={handleTypeVoieChange} value={typeVoie} />
                            </Form.Item>
                            <Form.Item>
                                <Input placeholder="Libelle voie" showCount maxLength={200} onChange={handleLibelleVoieChange} value={libelleVoie} />
                            </Form.Item>
                        </Flex>
                        <Form.Item>
                            <Input placeholder="Complement adresse" showCount maxLength={200} onChange={handleComplementAdresseChange} value={complementAdresse} />
                        </Form.Item>
                        <Flex justify="space-between">
                            <Form.Item>
                                <Input placeholder="Cedex" maxLength={200} style={{ width: "100px" }} onChange={handleCedexChange} value={cedex} />
                            </Form.Item>
                            <Form.Item>
                                <Input placeholder="Code postal" maxLength={10} style={{ width: "150px" }} onChange={handleCodePostalChange} value={codePostal} />
                            </Form.Item>
                            <Form.Item>
                                <Input placeholder="Code commune" maxLength={10} style={{ width: "100px" }} onChange={handleCodeCommuneChange} value={codeCommune} />
                            </Form.Item>
                            <Form.Item>
                                <Input placeholder="Libelle commune" maxLength={200} style={{ width: "150px" }} onChange={handleLibelleCommuneChange} value={libelleCommune} />
                            </Form.Item>
                        </Flex>

                        <Form.Item>
                            <Input placeholder="Code pays etranger" maxLength={10} style={{ width: "150px" }} onChange={handleCodePaysEtrangerChange} value={codePaysEtranger} />
                        </Form.Item>
                    </Drawer>
                </Form>
            </Drawer>
        </>
    );
});
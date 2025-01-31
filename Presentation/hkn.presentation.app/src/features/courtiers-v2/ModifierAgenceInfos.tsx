/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, CloseOutlined } from "@ant-design/icons";
import { Button, Flex, Form, Input, message, Space } from "antd";
import { observer } from "mobx-react-lite";
import { SetStateAction, useState } from "react";
import { Agence, ModifierAgenceCommand } from "../../app/models/courtiers/agences/Agence";
import { useStore } from "../../app/stores/Store";
import DropdownSelect from "../composants/DropdownSelect";
import { AgenceCoordonneesPostales, AjouterAgenceCoordonneesPostalesCommand, ModifierAgenceCoordonneesPostalesCommand } from "../../app/models/courtiers/agences/AgenceCoordonneesPostales";
import { CoordonneesPostalesTypeEnum } from "../../app/models/courtiers/common/CoordonneesPostalesTypeEnum";
import { EchangerRepresentantLegalCommand } from "../../app/models/courtiers/interlocuteurs/Interlocuteur";


interface IMyProps {
    majRender: (coordonnees: Agence[]) => void, agenceId: string, change: boolean, setChange, agence: Agence, interlocuteursNoms,
    representantLegal, setRepresentantLegal, statut, setStatut, raisonSociale, setRaisonSociale, nomCommercial, setNomCommercial, capitalSocial, setCapitalSocial, rcs, setRcs,
    coordonneesPostales, setCoordonneesPostales
}
export default observer(function ModifierAgenceInfos(props: IMyProps) {
    const { agenceStore, agenceCoordonneesPostalesStore, interlocuteurStore } = useStore();
    const { modifierAgenceFeature, recupererAgenceFeature } = agenceStore;
    const { modifierAgenceCoordonneesPostalesFeature, ajouterAgenceCoordonneesPostalesFeature, filtrerAgenceCoordonneesPostalesFeature } = agenceCoordonneesPostalesStore;
    const { echangerRepresentantLegalFeature } = interlocuteurStore;
    const [modifierAdresse, setModifierAdresse] = useState(false);

    const [numeroVoie, setNumeroVoie] = useState(props.coordonneesPostales?.numeroVoie);
    const [bis, setBis] = useState(props.coordonneesPostales?.bis);
    const [typeVoie, setTypeVoie] = useState(props.coordonneesPostales?.typeVoie);
    const [libelleVoie, setLibelleVoie] = useState(props.coordonneesPostales?.libelleVoie);
    const [complementAdresse, setComplementAdresse] = useState(props.coordonneesPostales?.complementAdresse);
    const [cedex, setCedex] = useState(props.coordonneesPostales?.cedex);
    const [codePostal, setCodePostal] = useState(props.coordonneesPostales?.codePostal);
    const [codeCommune, setCodeCommune] = useState(props.coordonneesPostales?.codeCommune);
    const [libelleCommune, setLibelleCommune] = useState(props.coordonneesPostales?.libelleCommune);
    const [codePaysEtranger, setCodePaysEtranger] = useState(props.coordonneesPostales?.codePaysEtranger);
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
        command.type = CoordonneesPostalesTypeEnum.Defaut;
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

    return (
        <>
            <Form
                name="layout-multiple-horizontal"
                layout="horizontal"
                style={{
                    maxWidth: 800,
                    border: "1px solid lightGray",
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
                <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'right' }}>
                    <Form.Item>
                        <Button shape="circle" style={{ borderColor: "green" }} onClick={handleChangeValidate}>
                            <CheckOutlined style={{ color: "green" }} />
                        </Button>
                    </Form.Item>
                    <Form.Item>
                        <Button shape="circle" style={{ borderColor: "gray" }} onClick={handleCancel}>
                            <CloseOutlined style={{ color: "gray" }} />
                        </Button>
                    </Form.Item>
                </Space>
                <Form.Item>
                    <DropdownSelect element={representantLegal} value={representantLegal.value} items={props.interlocuteursNoms} onclick={handleRepresentantLegalMenuClick} allowclear={false} disabled={false} />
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
                <Form.Item>
                    <a onClick={() => setModifierAdresse(true)} style={{ position: "absolute", bottom: "15px" }}>Modifier l'adresse ...</a>
                </Form.Item>
                {modifierAdresse ?
                    <>
                        <Flex justify="space-between">
                            <Form.Item>
                                <Input placeholder="Numero voie" maxLength={10} onChange={handleNumeroVoieChange} value={numeroVoie} />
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
                            <Form.Item>
                                <Input placeholder="Code pays etranger" maxLength={10} style={{ width: "150px" }} onChange={handleCodePaysEtrangerChange} value={codePaysEtranger} />
                            </Form.Item>
                        </Flex>
                    </>
                    : undefined
                }
            </Form>
        </>
    );
});
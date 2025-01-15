/* eslint-disable react-refresh/only-export-components */
import { EditOutlined, MinusOutlined, PlusOutlined } from "@ant-design/icons";
import { Button, Col, Drawer, Empty, Flex, Form, Row, Space, Tag, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { AgenceCoordonneesBancaires } from "../../app/models/courtiers/agences/AgenceCoordonneesBancaires";
import { useStore } from "../../app/stores/Store";
import TimerButton from "../composants/TimerButton";
import AjouterAgenceCoordonneesBancaires from "./AjouterAgenceCoordonneesBancaires";
import { CoordonneesBancairesType } from "../../app/models/courtiers/common/CoordonneesBancairesType";

interface IMyProps { coordonneesBancaires: AgenceCoordonneesBancaires[], setCoordonneesBancaires, agenceId: string }

export default observer(function ResumeAgenceCoordonneesBancaires(props: IMyProps) {
    const { agenceCoordonneesBancairesStore } = useStore();
    const { filtrerAgenceCoordonneesBancairesFeature, supprimerAgenceCoordonneesBancairesFeature } = agenceCoordonneesBancairesStore;
    const [boutonAction, setBoutonAction] = useState(false);

    const [changeCoordonnees, setChangeCoordonnees] = useState(false);
    const [ajoutCoordonnees, setAjoutCoordonnees] = useState(false);
    const [toDelete, setToDelete] = useState(false);
    const [localCoordonnees, setLocalCoordonnees] = useState<AgenceCoordonneesBancaires | undefined>(undefined);

    const [type, setType] = useState<CoordonneesBancairesType>(CoordonneesBancairesType.Defaut);
    const [titulaire, setTitulaire] = useState("");
    const [domiciliation, setDomiciliation] = useState("");
    const [iban, setIban] = useState("");
    const [bic, setBic] = useState("");

    function majRender(coordonnees: AgenceCoordonneesBancaires[]) {
        props.setCoordonneesBancaires(coordonnees);
    }

    const handleCancel = () => {
        setToDelete(false);
        setAjoutCoordonnees(false);
        setChangeCoordonnees(false);
    };

    const handleChangeClick = (coordonnee) => {
        setLocalCoordonnees(coordonnee);
        setType(coordonnee?.type);
        setIban(coordonnee?.iban);
        setBic(coordonnee?.bic);
        setTitulaire(coordonnee?.titulaire);
        setDomiciliation(coordonnee?.domiciliation);
        setChangeCoordonnees(true);
    };

    const handleAjoutClick = () => {
        setChangeCoordonnees(false);
        if (ajoutCoordonnees || changeCoordonnees) {
            setAjoutCoordonnees(false);
            setChangeCoordonnees(false);
        } else {
            const addedType = props.coordonneesBancaires?.length == 0 ? CoordonneesBancairesType.Defaut : CoordonneesBancairesType.Remboursement;
            setType(addedType);
            setIban("");
            setBic("");
            setTitulaire("");
            setDomiciliation("");
            setAjoutCoordonnees(true);
        }
    };

    return (
        <Flex justify="left" align="center" style={{ height: '100%' }}>
            <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap' }}>

                <Button id="button" shape="round" onClick={handleAjoutClick}
                    style={{
                        position: "absolute",
                        margin: "10px",
                        right: "0px",
                        color: ajoutCoordonnees || changeCoordonnees ? "red" : "green",
                        borderColor: ajoutCoordonnees || changeCoordonnees ? "red" : "green"
                    }}
                    disabled={props.coordonneesBancaires?.length == 2 }
                >
                    {ajoutCoordonnees || changeCoordonnees ?
                        <MinusOutlined />
                        : <PlusOutlined />
                    }
                </Button>
                <AjouterAgenceCoordonneesBancaires majRender={majRender} agenceId={props.agenceId} ajout={ajoutCoordonnees} setAjout={setAjoutCoordonnees} change={changeCoordonnees} setChange={setChangeCoordonnees} coordonneesBancaires={localCoordonnees}
                    type={type} setType={setType} iban={iban} setIban={setIban} bic={bic} setBic={setBic} titulaire={titulaire} setTitulaire={setTitulaire} domiciliation={domiciliation} setDomiciliation={setDomiciliation} />     

                <Row justify="center">
                    {props.coordonneesBancaires?.map(coordonnee => (
                        <Col style={{ border: "solid 1px gray", borderRadius: "10px", margin: "10px", padding: "10px", alignContent: "end" }}>
                            <div onMouseOver={() => setBoutonAction(true)} onMouseOut={() => setBoutonAction(false)}>
                                    <Flex justify="space-between">
                                    {coordonnee.type == "Remboursement" ? <Tag style={{ height: "22px" }}>Remboursement</Tag> : undefined}
                                    <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'right' }}>
                                            {boutonAction ?
                                            <>
                                                <Button shape="circle" style={{ borderColor: "darkorange" }} onClick={() => handleChangeClick(coordonnee)}>
                                                    <EditOutlined style={{ color: "darkorange" }} />
                                                </Button>
                                                <TimerButton timer={10} whileWaiting={setToDelete} disabled={coordonnee.type == "Defaut"} onClick={() =>
                                                    supprimerAgenceCoordonneesBancairesFeature(props.agenceId, coordonnee.id)
                                                        .then(() => {
                                                            filtrerAgenceCoordonneesBancairesFeature(props.agenceId, "agenceId=" + props.agenceId + "&InclureNonActif=false")
                                                                .then(() => {
                                                                    majRender(agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires!);
                                                                    handleCancel();
                                                                })
                                                        })}
                                                />
                                            </>
                                            : undefined
                                            }
                                        </Space>
                                    </Flex>
                                <p>{coordonnee.titulaire}</p>
                                <p><b>{coordonnee.iban.match(/.{1,4}/g)?.join(' ')}</b></p>
                                <p>{coordonnee.bic}</p>
                                    <p style={{ fontSize: "80%" }}>{coordonnee.domiciliation}</p>
                            </div>
                        </Col>
                    ))}
                    {props.coordonneesBancaires?.length == 0
                        ? <Empty image={Empty.PRESENTED_IMAGE_SIMPLE} />
                        : undefined
                    }
                </Row>
            </Typography.Title>
        </Flex>
    );
});
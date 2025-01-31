/* eslint-disable react-refresh/only-export-components */
import { EditOutlined, MinusOutlined, PlusOutlined } from "@ant-design/icons";
import { Button, Col, Flex, Form, Row, Space, Typography } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { AgenceCoordonneesBancaires } from "../../app/models/courtiers/agences/AgenceCoordonneesBancaires";
import { CoordonneesBancairesTypeEnum } from "../../app/models/courtiers/common/CoordonneesBancairesTypeEnum";
import { useStore } from "../../app/stores/Store";
import TimerButton from "../composants/TimerButton";
import AjouterAgenceCoordonneesBancaires from "./AjouterAgenceCoordonneesBancaires";

interface IMyProps { coordonneesBancaires: AgenceCoordonneesBancaires[], setCoordonneesBancaires, agenceId: string }

export default observer(function ResumeAgenceCoordonneesBancaires(props: IMyProps) {
    const { agenceCoordonneesBancairesStore } = useStore();
    const { filtrerAgenceCoordonneesBancairesFeature, supprimerAgenceCoordonneesBancairesFeature } = agenceCoordonneesBancairesStore;
    const [hover, setHover] = useState(false);

    const [changeCoordonnees, setChangeCoordonnees] = useState(false);
    const [ajoutCoordonnees, setAjoutCoordonnees] = useState(false);
    const [toDelete, setToDelete] = useState(false);
    const [localCoordonnees, setLocalCoordonnees] = useState<AgenceCoordonneesBancaires | undefined>(undefined);

    const [type, setType] = useState<CoordonneesBancairesTypeEnum>(CoordonneesBancairesTypeEnum.Defaut);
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
            const addedType = props.coordonneesBancaires?.length == 0 ? CoordonneesBancairesTypeEnum.Defaut : CoordonneesBancairesTypeEnum.Remboursement;
            setType(addedType);
            setIban("");
            setBic("");
            setTitulaire("");
            setDomiciliation("");
            setAjoutCoordonnees(true);
        }
    };

    return (
        <div onMouseEnter={() => setHover(true)}
            onMouseLeave={() => setHover(false)}
            style={{ height: '100%', border: "1px solid lightgray", backgroundColor: "transparent" }}
        >
            <Flex justify="center" align="center" style={{ height: '100%' }}>
                <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap' }}>
                    <Button id="button" shape="round" onClick={handleAjoutClick}
                        style={{
                            position: "absolute",
                            margin: "10px",
                            right: "0px",
                            color: ajoutCoordonnees || changeCoordonnees ? "gray" : "green",
                            borderColor: ajoutCoordonnees || changeCoordonnees ? "gray" : "green"
                        }}
                        disabled={props.coordonneesBancaires?.length == 2 }
                    >
                        {ajoutCoordonnees || changeCoordonnees ?
                            <MinusOutlined />
                            : <PlusOutlined />
                        }
                    </Button>
                    {ajoutCoordonnees || changeCoordonnees ?
                        <AjouterAgenceCoordonneesBancaires majRender={majRender} agenceId={props.agenceId} ajout={ajoutCoordonnees} setAjout={setAjoutCoordonnees} change={changeCoordonnees} setChange={setChangeCoordonnees} coordonneesBancaires={localCoordonnees}
                            type={type} setType={setType} iban={iban} setIban={setIban} bic={bic} setBic={setBic} titulaire={titulaire} setTitulaire={setTitulaire} domiciliation={domiciliation} setDomiciliation={setDomiciliation} />
                        : undefined
                    }
                    <Row justify="center">
                        {props.coordonneesBancaires?.map(coordonnee => (
                            <Col style={{ border: "solid 1px gray", borderRadius: "10px", margin: "10px", padding: "10px" }}>
                                <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'right' }}>
                                    <Form.Item>
                                        <Button shape="circle" style={{ borderColor: "darkorange" }} onClick={() => handleChangeClick(coordonnee)}>
                                            <EditOutlined style={{ color: "darkorange" }} />
                                        </Button>
                                    </Form.Item>
                                    {coordonnee.type != "Defaut" ?
                                        <Form.Item>
                                            <TimerButton timer={10} whileWaiting={setToDelete} onClick={() =>
                                                supprimerAgenceCoordonneesBancairesFeature(props.agenceId, coordonnee.id)
                                                    .then(() => {
                                                        filtrerAgenceCoordonneesBancairesFeature(props.agenceId, "agenceId=" + props.agenceId + "&InclureNonActif=false")
                                                            .then(() => {
                                                                majRender(agenceCoordonneesBancairesStore.AgencesCoordonneesBancaires!);
                                                                handleCancel();
                                                            })
                                                    })}
                                            />
                                        </Form.Item>
                                        : undefined
                                    }
                                </Space>
                                <p>IBAN : {coordonnee.iban.match(/.{1,4}/g)?.join(' ')}</p>
                                <p>BIC : {coordonnee.bic}</p>
                                <p>Type : {coordonnee.type}</p>
                                <p>Titulaire : {coordonnee.titulaire}</p>
                                <p>Domiciliation : {coordonnee.domiciliation}</p>
                            </Col>
                        ))}
                    </Row>
                </Typography.Title>
            </Flex>
        </div>
    );
});
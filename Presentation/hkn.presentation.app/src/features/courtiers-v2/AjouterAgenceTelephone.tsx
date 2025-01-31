/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined } from "@ant-design/icons";
import { Button, Form, Input, message, Space } from "antd";
import { observer } from "mobx-react-lite";
import { SetStateAction } from "react";
import { AgenceTelephone, AjouterAgenceTelephoneCommand, ModifierAgenceTelephoneCommand } from "../../app/models/courtiers/agences/AgenceTelephone";
import { telephoneFonctionItems } from "../../app/models/courtiers/common/TelephoneFonctionEnum";
import { useStore } from "../../app/stores/Store";
import DropdownSelect from "../composants/DropdownSelect";


interface IMyProps {
    majRender: (telephone: AgenceTelephone[]) => void, agenceId: string, ajout: boolean, setAjout, change: boolean, setChange, telephone: AgenceTelephone
    fonction, setFonction, numeroTelephone, setNumeroTelephone, libelle, setLibelle, telephoneDefaut: boolean
}

export default observer(function AjouterAgenceTelephone(props: IMyProps) {
    const { agenceTelephoneStore } = useStore();
    const { ajouterAgenceTelephoneFeature, filtrerAgenceTelephoneFeature, modifierAgenceTelephoneFeature } = agenceTelephoneStore;


    const handleFonctionMenuClick = (e: { key: SetStateAction<string>; }) => {
        props.setFonction(e);
        message.info('Vous avez selectionne le fonction ' + e);
    };

    const handleNumeroTelephoneChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setNumeroTelephone(event.currentTarget.value);
    }

    const handleLibelleChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setLibelle(event.currentTarget.value);
    }

    const handleChangeValidate = () => {

        if (props.change) {
            const newTelephone = new AgenceTelephone(props.telephone);
            newTelephone.numeroTelephone = props.numeroTelephone;
            newTelephone.libelle = props.libelle;

            const command = new ModifierAgenceTelephoneCommand();
            command.telephone = newTelephone;
            modifierAgenceTelephoneFeature(props.agenceId, command)
                .then(() => {
                    message.info('AgenceTelephone mise a jour');
                    filtrerAgenceTelephoneFeature(props.agenceId, "agenceId=" + props.agenceId + "&InclureNonActif=false")
                        .then(() => {
                            props.majRender(agenceTelephoneStore.AgencesTelephones!);
                            props.setChange(false);
                            props.setAjout(false);
                        })
                });
        }
        if (props.ajout) {
            const command = new AjouterAgenceTelephoneCommand();
            command.agenceId = props.agenceId;
            command.fonction = props.fonction;
            command.numeroTelephone = props.numeroTelephone;
            command.libelle = props.libelle;

            ajouterAgenceTelephoneFeature(props.agenceId, command)
                .then(() => {
                    message.info('AgenceTelephone ajoutee');
                    filtrerAgenceTelephoneFeature(props.agenceId, "agenceId=" + props.agenceId + "&InclureNonActif=false")
                        .then(() => {
                            props.majRender(agenceTelephoneStore.AgencesTelephones!);
                            props.setAjout(false);
                            props.setChange(false);
                        })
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
                            <DropdownSelect element={props.fonction} value={props.fonction} items={telephoneFonctionItems} onclick={handleFonctionMenuClick} allowclear={false} disabled={props.telephoneDefaut} />
                        </Form.Item>
                        <Form.Item>
                            <Input placeholder="NumeroTelephone" showCount maxLength={15} onChange={handleNumeroTelephoneChange} value={props.numeroTelephone} />
                        </Form.Item>
                        <Form.Item>
                            <Input placeholder="Libelle" showCount maxLength={10} onChange={handleLibelleChange} value={props.libelle} />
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
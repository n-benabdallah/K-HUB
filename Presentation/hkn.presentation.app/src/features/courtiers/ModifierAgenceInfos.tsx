/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, CloseOutlined } from "@ant-design/icons";
import { Button, Form, Input, message, Space } from "antd";
import { observer } from "mobx-react-lite";
import { SetStateAction } from "react";
import { Agence, ModifierAgenceCommand } from "../../app/models/courtiers/agences/Agence";
import { useStore } from "../../app/stores/Store";
import DropdownSelect from "../composants/DropdownSelect";


interface IMyProps {
    majRender: (coordonnees: Agence[]) => void, agenceId: string, change: boolean, setChange, agence: Agence, interlocuteursNoms,
    dirigeant, setDirigeant, statut, setStatut, raisonSociale, setRaisonSociale, nomCommercial, setNomCommercial, capitalSocial, setCapitalSocial, rcs, setRcs
}
export default observer(function ModifierAgenceInfos(props: IMyProps) {
    const { agenceStore } = useStore();
    const { modifierAgenceFeature, recupererAgenceFeature } = agenceStore;

    const handleDirigeantMenuClick = (e: { key: SetStateAction<string>; }) => {
        //props.set(e);
        message.info('Vous avez selectionne le type ' + e);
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

    const handleCancel = () => {
        props.setChange(false);
    };

    const handleChangeValidate = () => {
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
                    <DropdownSelect element={props.dirigeant?.nom + " " + props.dirigeant?.prenom} value={props.dirigeant?.id} items={props.interlocuteursNoms} onclick={handleDirigeantMenuClick} allowclear={false} disabled={false} />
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
            </Form>
        </>
    );
});
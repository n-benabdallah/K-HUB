/* eslint-disable react-refresh/only-export-components */
import { Drawer, Flex, Form, Input, message } from "antd";
import { observer } from "mobx-react-lite";
import BoutonAction from "../../../composants/commun/BoutonAction";
import { BoutonShapeEnum, BoutonSizeEnum } from "../../../composants/commun/BoutonEnum";
import BoutonNeutre from "../../../composants/commun/BoutonNeutre";
import DropdownSelect from "../../../composants/commun/DropdownSelect";
import ReturnDiv from "../../../composants/commun/ReturnDiv";
import { AgenceTelephone, ModifierAgenceTelephoneCommand, FiltrerAgenceTelephoneCommand, AjouterAgenceTelephoneCommand } from "../../../services/models/courtiers/agences/AgenceTelephone";
import { TelephoneFonctionEnum, telephoneFonctionItems } from "../../../services/models/courtiers/common/TelephoneFonctionEnum";
import { useStore } from "../../../services/stores/Store";

interface IMyProps {
    agenceId: string,
    telephone: AgenceTelephone
    setTelephones: (arg0: AgenceTelephone[]) => void,
    fonction: string | TelephoneFonctionEnum, setFonction: (arg0: string | TelephoneFonctionEnum) => void,
    numeroTelephone: string | undefined, setNumeroTelephone: (arg0: string) => void,
    libelle: string, setLibelle: (arg0: string) => void,
    ajout: boolean, setAjout: (arg0: boolean) => void,
    change: boolean, setChange: (arg0: boolean) => void,
    telephoneDefaut: boolean
}

export default observer(function AjouterAgenceTelephone(props: IMyProps) {
    const { agenceTelephoneStore } = useStore();
    const { ajouterAgenceTelephoneFeature, filtrerAgenceTelephoneFeature, modifierAgenceTelephoneFeature } = agenceTelephoneStore;


    const handleFonctionMenuClick = (e: string) => {
        props.setFonction(e);
        message.info('Vous avez selectionne le fonction ' + e);
    };

    const handleNumeroTelephoneChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setNumeroTelephone(event.currentTarget.value);
    }

    const handleLibelleChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setLibelle(event.currentTarget.value);
    }

    const handleCancel = () => {
        props.setChange(false);
        props.setAjout(false);
    };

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

                    const telephoneFiltre = new FiltrerAgenceTelephoneCommand();
                    telephoneFiltre.agenceId = props.agenceId;
                    telephoneFiltre.inclureSupprime = false;
                    filtrerAgenceTelephoneFeature(props.agenceId, telephoneFiltre)
                        .then(() => {
                            const tels = agenceTelephoneStore.AgencesTelephones;
                            props.setTelephones(tels == undefined ? [] : tels);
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

                    const telephoneFiltre = new FiltrerAgenceTelephoneCommand();
                    telephoneFiltre.agenceId = props.agenceId;
                    telephoneFiltre.inclureSupprime = false;
                    filtrerAgenceTelephoneFeature(props.agenceId, telephoneFiltre)
                        .then(() => {
                            const tels = agenceTelephoneStore.AgencesTelephones;
                            props.setTelephones(tels == undefined ? [] : tels);
                            props.setAjout(false);
                            props.setChange(false);
                        })
                });
        }
    };

    return (
        <ReturnDiv
            content={
                <Drawer
                    title={props.ajout ? "Ajouter telephone" : props.change ? "Modifier telephone" : undefined}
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
                        <Form.Item>
                            <DropdownSelect
                                element={props.fonction}
                                value={props.fonction}
                                items={telephoneFonctionItems}
                                onclick={handleFonctionMenuClick}
                                disabled={props.telephoneDefaut}
                            />
                        </Form.Item>
                        <Form.Item>
                            <Input placeholder="NumeroTelephone" showCount maxLength={15} onChange={handleNumeroTelephoneChange} value={props.numeroTelephone} />
                        </Form.Item>
                        <Form.Item>
                            <Input placeholder="Libelle" showCount maxLength={100} onChange={handleLibelleChange} value={props.libelle} />
                        </Form.Item>
                    </Form>
                </Drawer>
            }
        />
    );
});
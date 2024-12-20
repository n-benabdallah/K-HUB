import { CheckOutlined, CloseOutlined } from "@ant-design/icons";
import { Button, Drawer, Form, Input, message, Space } from "antd";
import TextArea from "antd/es/input/TextArea";
import { SetStateAction, useState } from "react";
import { LienTache } from "../../app/models/taches/LienTache";
import { ModifierTacheCommand, Tache } from "../../app/models/taches/Tache";
import { categorieItems } from '../../app/models/taches/TacheCategorie';
import { criticiteItems } from '../../app/models/taches/TacheCriticite';
import { typeItems } from '../../app/models/taches/TacheType';
import { useStore } from "../../app/stores/Store";
import DropdownSelect from "../composants/DropdownSelect";

interface IMyProps {
    majRender: (liens: LienTache[]) => void, afficherSupprimes: boolean, coucheMetier, coucheMetierId, lienTache: LienTache, changeTache: boolean, setChangeTache, setOpenDetail,
    statut, setStatut, categorie, setCategorie, type, setType, criticite, setCriticite, description, setDescription, titre, setTitre, personneAffecteeId, setPersonneAffecteeId
}

const ModifierTache: React.FC = (props: IMyProps) => {
    const { tacheStore } = useStore();
    const { modifierTacheFeature, filtrerTachesFeature } = tacheStore;
    const [toDelete, setToDelete] = useState(false);
    //const [changeTache, setChangeTache] = useState(false);
    //const [afficheDetails, setOpenDetail] = useState(false);

    const userIds = ([
        { value: "3fa85f64-5717-4562-b3fc-2c963f66afa6", key: "3fa85f64-5717-4562-b3fc-2c963f66afa6", label: "Jaques" },
        { value: "01eea2bd-89f8-4d7b-92cd-1fce8ddd7208", key: "01eea2bd-89f8-4d7b-92cd-1fce8ddd7208", label: "Daniel" },
        { value: "5169e99e-28a5-4d37-c5f0-08dc91d72b61", key: "5169e99e-28a5-4d37-c5f0-08dc91d72b61", label: "Harry" },
        { value: "562c1772-06aa-4121-b8cb-692fb72f7229", key: "562c1772-06aa-4121-b8cb-692fb72f7229", label: "Cover" },
        { value: "076193ee-adc0-4c1d-8f85-2e9ac8c5a047", key: "076193ee-adc0-4c1d-8f85-2e9ac8c5a047", label: "Jean" },
        { value: "0beafe91-5fa7-4883-b9b2-3db519260eba", key: "0beafe91-5fa7-4883-b9b2-3db519260eba", label: "Peuplu" }
    ]);

    const handleUserIdsMenuClick = (e: { key: SetStateAction<string>; }) => {
        props.setPersonneAffecteeId(e);
    };

    const handleStatutMenuClick = (e: { key: SetStateAction<string>; }) => {
        props.setStatut(e);
        message.info('Vous avez selectionne le statut ' + e);
    };

    const handleTypeMenuClick = (e: { key: SetStateAction<string>; }) => {
        props.setType(e);
        message.info('Vous avez selectionne le type ' + e);
    };

    const handleCategorieMenuClick = (e: { key: SetStateAction<string>; }) => {
        props.setCategorie(e);
        message.info('Vous avez selectionne la categorie ' + e);
    };

    const handleCriticiteMenuClick = (e: { key: SetStateAction<string>; }) => {
        props.setCriticite(e);
        message.info('Vous avez selectionne le niveau de criticite ' + e);
    };

    const handleTitreChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        props.setTitre(event.currentTarget.value);
    }

    const handleDescriptionChange = (event: React.ChangeEvent<HTMLTextAreaElement>) => {
        props.setDescription(event.currentTarget.value);
    }

    //const handleCancel = () => {
    //    setToDelete(false);
    //    props.setChangeTache(false);
    //    setOpenDetail(false);
    //};

    const handleCancel = () => {
        props.setStatut(props.lienTache?.tache?.statut);
        props.setCategorie(props.lienTache?.tache?.categorie);
        props.setType(props.lienTache?.tache?.type);
        props.setCriticite(props.lienTache?.tache?.criticite);
        props.setDescription(props.lienTache?.tache?.description);
        props.setTitre(props.lienTache?.tache?.titre);
        props.setPersonneAffecteeId(props.lienTache?.tache?.personneAffecteeId);

        setToDelete(false);
        props.setChangeTache(false);
        props.setOpenDetail(false);
    };

    const handleChangeValidate = () => {
        const updatedTache = new Tache(props.lienTache?.tache);
        updatedTache.statut = props.statut;
        updatedTache.categorie = props.categorie;
        updatedTache.type = props.type;
        updatedTache.criticite = props.criticite;
        updatedTache.description = props.description;
        updatedTache.titre = props.titre;
        updatedTache.personneAffecteeId = props.personneAffecteeId;
        const command = new ModifierTacheCommand();
        command.tache = updatedTache;
        modifierTacheFeature(command)
        .then(() => {
            message.info('Tache mise a jour');
            //props.setLocalLienTache(tacheStore.lienTache);
            filtrerTachesFeature("CoucheMetierId=" + props.coucheMetierId + "&CoucheMetier=" + props.coucheMetier + "&InclureSupprime=" + props.afficherSupprimes)
            .then(() => {
                props.majRender(tacheStore.liensTaches!);
                props.setChangeTache(false);
            })
        });
    };

    return (
        <>
            <Drawer
                title={props.changeTache ? "Modifier tache" : undefined}
                placement="right"
                onClose={handleCancel}
                open={props.changeTache}
                closable={false}
                width={600}
                extra={
                    <Space>
                        <Button shape="circle" style={{ borderColor: "gray" }} onClick={handleCancel}>
                            <CloseOutlined style={{ color: "gray" }} />
                        </Button>
                        <Button type={props.statut == "brouillon" ? "dashed" : "default"} shape="circle" style={{ borderColor: props.statut == "brouillon" ? "lightgreen" : "green" }} onClick={handleChangeValidate}>
                            <CheckOutlined style={{ color: props.statut == "brouillon" ? "lightgreen" : "green" }} />
                        </Button>
                    </Space>
                }
            >
                <Form.Item>
                    <DropdownSelect element={props.statut} value={props.statut} items={[
                        { value: 'Publie', label: 'Publie', key: 'Publie', disabled: props.lienTache?.tache?.statut == "Termine" || props.lienTache?.tache?.statut == "EnCours" || props.lienTache?.tache?.statut == "EnAttente" },
                        { value: 'EnCours', label: 'En Cours', key: 'EnCours', disabled: props.lienTache?.tache?.statut == "Termine" || props.lienTache?.tache?.statut == "Brouillon" },
                        { value: 'EnAttente', label: 'En Attente', key: 'EnAttente', disabled: props.lienTache?.tache?.statut == "Termine" || props.lienTache?.tache?.statut == "Brouillon" || props.lienTache?.tache?.statut == "Publie" },
                        { value: 'Termine', label: 'Termine', key: 'Termine', disabled: props.lienTache?.tache?.statut == "Brouillon" || props.lienTache?.tache?.statut == "Publie" }
                    ]} onclick={handleStatutMenuClick} />
                </Form.Item>
                <Form.Item>
                    <DropdownSelect element={props.criticite} value={props.criticite} items={criticiteItems} onclick={handleCriticiteMenuClick} />
                </Form.Item>
                <Form.Item>
                    <DropdownSelect element={props.categorie} value={props.categorie} items={categorieItems} onclick={handleCategorieMenuClick} />
                </Form.Item>
                <Form.Item>
                    <DropdownSelect element={props.type} value={props.type} items={typeItems} onclick={handleTypeMenuClick} />
                </Form.Item>
                <Form.Item>
                    <Input disabled={props.lienTache?.estSupprime || toDelete} maxLength={100} onChange={handleTitreChange} value={props.titre} />
                </Form.Item>
                <Form.Item>
                    <TextArea showCount disabled={props.lienTache?.estSupprime || toDelete} maxLength={200} rows={4} onChange={handleDescriptionChange} value={props.description} />
                </Form.Item>
                <Form.Item>
                    <Space>
                        <p>Affectation : </p>
                        <DropdownSelect element={userIds.find(e => e.value == props.personneAffecteeId)?.label} value={props.personneAffecteeId} items={userIds} onclick={handleUserIdsMenuClick} />
                    </Space>
                </Form.Item>
            </Drawer>
        </>
    );
};

export default ModifierTache;


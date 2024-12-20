/* eslint-disable react-refresh/only-export-components */
import { MinusOutlined, PlusOutlined } from '@ant-design/icons';
import { Button, Space } from 'antd';
import { observer } from 'mobx-react-lite';
import { useEffect, useState } from 'react';
import { LienTache } from '../../app/models/taches/LienTache';
import { useStore } from '../../app/stores/Store';
import CreerTache from './CreerTache';
import FiltrerTaches from './FiltrerTaches';
import ListeTaches from './ListeTaches';
import ModalTache from './ModalTache';
import ModifierTache from './ModifierTache';

interface IMyProps { coucheMetier : string, coucheMetierId : string|undefined }

export default observer(function Taches(props: IMyProps) {
    const { tacheStore } = useStore();
    const { filtrerTachesFeature } = tacheStore;
    const [localLiensTaches, setLocalLiensTaches] = useState(tacheStore.liensTaches);
    const [afficherSupprimes, setAfficherSupprimes] = useState(false);
    const [openDetail, setOpenDetail] = useState(false);
    const [creationTache, setCreationTache] = useState(false);
    const [changeTache, setChangeTache] = useState(false);


    const [statut, setStatut] = useState(tacheStore.tache?.statut);
    const [categorie, setCategorie] = useState(tacheStore.tache?.categorie);
    const [type, setType] = useState(tacheStore.tache?.type);
    const [criticite, setCriticite] = useState(tacheStore.tache?.criticite);
    const [description, setDescription] = useState(tacheStore.tache?.description);
    const [titre, setTitre] = useState(tacheStore.tache?.titre);
    const [personneAffecteeId, setPersonneAffecteeId] = useState(tacheStore.tache?.personneAffecteeId);

    function majRender(liens: LienTache[]) {
        setLocalLiensTaches(liens);
    }

    useEffect(() => {
        filtrerTachesFeature("CoucheMetierId=" + props.coucheMetierId + "&CoucheMetier=" + props.coucheMetier + "&InclureSupprime=" + false)
        .then(() => {
            console.log(tacheStore.liensTaches);
            setLocalLiensTaches(tacheStore.liensTaches);
            majRender(tacheStore.liensTaches!);
        })
    }, [filtrerTachesFeature])


    const handleChangeClick = () => {
        setStatut(tacheStore.lienTache?.tache?.statut);
        setCategorie(tacheStore.lienTache?.tache?.categorie);
        setType(tacheStore.lienTache?.tache?.type);
        setCriticite(tacheStore.lienTache?.tache?.criticite);
        setDescription(tacheStore.lienTache?.tache?.description);
        setTitre(tacheStore.lienTache?.tache?.titre);
        setPersonneAffecteeId(tacheStore.lienTache?.tache?.personneAffecteeId);
        setChangeTache(true);
    };

    const handleDetailClick = () => {
        setStatut(tacheStore.lienTache?.tache?.statut);
        setCategorie(tacheStore.lienTache?.tache?.categorie);
        setType(tacheStore.lienTache?.tache?.type);
        setCriticite(tacheStore.lienTache?.tache?.criticite);
        setDescription(tacheStore.lienTache?.tache?.description);
        setTitre(tacheStore.lienTache?.tache?.titre);
        setPersonneAffecteeId(tacheStore.lienTache?.tache?.personneAffecteeId);
        setOpenDetail(true);
    };

    return (
        <>
            <Space
                direction="vertical"
                size="middle"
                style={{
                    display: 'flex',
                }}
            >
                <Button id="button" style={{ position: "absolute", margin: "10px", right: "0px", color: creationTache ? "gray" : "green", borderColor: creationTache ? "gray" : "green" }} shape="round" onClick={() => setCreationTache(creationTache ? false : true)}>
                    {creationTache ?
                        <MinusOutlined />
                        : <PlusOutlined />
                    }
                </Button>
                <CreerTache majRender={majRender} afficherSupprimes={afficherSupprimes} coucheMetier={props.coucheMetier} coucheMetierId={props.coucheMetierId} creationTache={creationTache} setCreationTache={setCreationTache} />
                <FiltrerTaches majRender={majRender} setAfficherSupprimes={setAfficherSupprimes} coucheMetier={props.coucheMetier} coucheMetierId={props.coucheMetierId} />
                <ListeTaches majRender={majRender} localLiensTaches={localLiensTaches} handleDetailClick={handleDetailClick} handleChangeClick={handleChangeClick} afficherSupprimes={afficherSupprimes} coucheMetier={props.coucheMetier} coucheMetierId={props.coucheMetierId} />
            </Space>
            <ModalTache majRender={majRender} afficherSupprimes={afficherSupprimes} coucheMetier={props.coucheMetier} coucheMetierId={props.coucheMetierId} lienTache={tacheStore.lienTache} openDetail={openDetail} setChangeTache={setChangeTache} setOpenDetail={setOpenDetail}
                statut={statut} setStatut={setStatut} categorie={categorie} setCategorie={setCategorie} type={type} setType={setType} criticite={criticite} setCriticite={setCriticite} description={description} setDescription={setDescription}
                titre={titre} setTitre={setTitre} personneAffecteeId={personneAffecteeId} setPersonneAffecteeId={setPersonneAffecteeId} handleChangeClick={handleChangeClick} />
            <ModifierTache majRender={majRender} afficherSupprimes={afficherSupprimes} coucheMetier={props.coucheMetier} coucheMetierId={props.coucheMetierId} lienTache={tacheStore.lienTache} changeTache={changeTache} setChangeTache={setChangeTache} setOpenDetail={setOpenDetail}
                statut={statut} setStatut={setStatut} categorie={categorie} setCategorie={setCategorie} type={type} setType={setType} criticite={criticite} setCriticite={setCriticite} description={description} setDescription={setDescription}
                titre={titre} setTitre={setTitre} personneAffecteeId={personneAffecteeId} setPersonneAffecteeId={setPersonneAffecteeId} />
        </>
    );
});
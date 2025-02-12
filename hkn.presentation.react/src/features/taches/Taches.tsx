/* eslint-disable react-refresh/only-export-components */
import { MinusOutlined, PlusOutlined } from '@ant-design/icons';
import { Space } from 'antd';
import { observer } from 'mobx-react-lite';
import { useEffect, useState } from 'react';
import { useStore } from '../../app/stores/Store';
import BoutonAction from '../composants/BoutonAction';
import CreerTache from './CreerTache';
import FiltrerTaches from './FiltrerTaches';
import ListeTaches from './ListeTaches';
import ModalTache from './ModalTache';
import ModifierTache from './ModifierTache';
import ReturnDiv from '../composants/ReturnDiv';
import { BoutonShape, BoutonSize } from '../composants/BoutonEnum';

interface IMyProps {
    coucheMetierId: string,
    coucheMetier: string
}

export default observer(function Taches(props: IMyProps) {
    const { tacheStore } = useStore();
    const { filtrerTachesFeature } = tacheStore;

    const [localLiensTaches, setLocalLiensTaches] = useState(tacheStore.liensTaches);
    const [statut, setStatut] = useState(tacheStore.tache?.statut);
    const [categorie, setCategorie] = useState(tacheStore.tache?.categorie);
    const [type, setType] = useState(tacheStore.tache?.type);
    const [criticite, setCriticite] = useState(tacheStore.tache?.criticite);
    const [description, setDescription] = useState(tacheStore.tache?.description);
    const [titre, setTitre] = useState(tacheStore.tache?.titre);
    const [personneAffecteeId, setPersonneAffecteeId] = useState(tacheStore.tache?.personneAffecteeId);

    const [afficherSupprimes, setAfficherSupprimes] = useState(false);
    const [openDetail, setOpenDetail] = useState(false);
    const [creationTache, setCreationTache] = useState(false);
    const [changeTache, setChangeTache] = useState(false);

    useEffect(() => {
        filtrerTachesFeature("CoucheMetierId=" + props.coucheMetierId + "&CoucheMetier=" + props.coucheMetier + "&InclureSupprime=" + false)
            .then(() => {
                console.log(tacheStore.liensTaches);
                setLocalLiensTaches(tacheStore.liensTaches);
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
        <ReturnDiv
            content={
                <>
                    <Space direction="vertical" style={{display: 'flex'}}>
                        <div style={{ float: "right" }}>
                            <BoutonAction shape={BoutonShape.round} size={BoutonSize.default} content={creationTache ? <MinusOutlined /> : <PlusOutlined />} onClick={() => setCreationTache(creationTache ? false : true)} />
                        </div>
                        <CreerTache
                            setLiensTaches={setLocalLiensTaches}
                            coucheMetier={props.coucheMetier}
                            coucheMetierId={props.coucheMetierId}
                            creationTache={creationTache} setCreationTache={setCreationTache}
                            afficherSupprimes={afficherSupprimes}
                        />
                        <FiltrerTaches
                            setLiensTaches={setLocalLiensTaches}
                            coucheMetierId={props.coucheMetierId}
                            coucheMetier={props.coucheMetier}
                            setAfficherSupprimes={setAfficherSupprimes}
                        />
                        <ListeTaches
                            liensTaches={localLiensTaches} setLiensTaches={setLocalLiensTaches}                    
                            handleDetailClick={handleDetailClick}
                            handleChangeClick={handleChangeClick}
                            coucheMetierId={props.coucheMetierId}
                            coucheMetier={props.coucheMetier}
                            afficherSupprimes={afficherSupprimes}
                            actionsDisabeled={false}
                        />
                    </Space>

                    <ModalTache
                        lienTache={tacheStore.lienTache!}
                        setLiensTaches={setLocalLiensTaches}
                        coucheMetierId={props.coucheMetierId}
                        coucheMetier={props.coucheMetier}
                        statut={statut} setStatut={setStatut}
                        categorie={categorie} setCategorie={setCategorie}
                        type={type} setType={setType}
                        criticite={criticite} setCriticite={setCriticite}
                        titre={titre} setTitre={setTitre}
                        description={description} setDescription={setDescription}
                        personneAffecteeId={personneAffecteeId} setPersonneAffecteeId={setPersonneAffecteeId}
                        handleChangeClick={handleChangeClick}
                        openDetail={openDetail} setOpenDetail={setOpenDetail}
                        setChangeTache={setChangeTache}
                        afficherSupprimes={afficherSupprimes}
                    />
                    <ModifierTache
                        lienTache={tacheStore.lienTache!}
                        setLiensTaches={setLocalLiensTaches}
                        coucheMetierId={props.coucheMetierId}
                        coucheMetier={props.coucheMetier}
                        statut={statut} setStatut={setStatut}
                        categorie={categorie} setCategorie={setCategorie}
                        type={type} setType={setType}
                        criticite={criticite} setCriticite={setCriticite}
                        titre={titre} setTitre={setTitre}
                        description={description} setDescription={setDescription}
                        personneAffecteeId={personneAffecteeId} setPersonneAffecteeId={setPersonneAffecteeId}
                        changeTache={changeTache} setChangeTache={setChangeTache}
                        setOpenDetail={setOpenDetail}
                        afficherSupprimes={afficherSupprimes}
                    />
                </>
            }
        /> 
    );
});
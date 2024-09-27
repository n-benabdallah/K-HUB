/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, ClockCircleOutlined, LockOutlined, WarningOutlined } from '@ant-design/icons';
import { Divider, List, Space } from 'antd';
import { observer } from 'mobx-react-lite';
import { useEffect, useState } from 'react';
import { LienTache } from '../../app/models/taches/LienTache';
import { useStore } from '../../app/stores/Store';
import MenuTroisPoints from '../Composants/MenuTroisPoints';
import CreerTache from './CreerTache';
import FiltrerTaches from './FiltrerTaches';
import ModalTache from './ModalTache';
import { criticiteItems } from '../../app/models/taches/TacheCriticite'
import { categorieItems } from '../../app/models/taches/TacheCategorie'
import { users } from '../../app/models/Users'

interface IMyProps { selectedOption: string, }

export default observer(function TachesList(props: IMyProps) {
    const { tacheStore } = useStore();
    const { loadTache, updateTache, deleteTache, listAllTaches, restoreTache } = tacheStore;
    const [localLiensTaches, setLocalLiensTaches] = useState(tacheStore.liensTaches);
    const [localLienTache, setLocalLienTache] = useState(tacheStore.liensTaches);
    const [localSelectedOption, setLocalSelectedOption] = useState(props.selectedOption);
    const [afficherSupprimes, setAfficherSupprimes] = useState(false);
    const [open, setOpen] = useState(false);
    
    if (props.selectedOption != localSelectedOption) {
        listAllTaches(false)
        .then(() => {
            setLocalLiensTaches(tacheStore.liensTaches);
            majRender(tacheStore.liensTaches!);
        })
        setLocalSelectedOption(props.selectedOption);
    }

    function majRender(liens: LienTache[]) {
        setLocalLiensTaches(liens);
    }

    function handleDetailler(id) {
        loadTache(id)
        .then(() => {
            console.log(tacheStore.liensTaches);
            setLocalLienTache(tacheStore.lienTache);
            setOpen(true);
        })
    }

    useEffect(() => {
        listAllTaches(false)
        .then(() => {
            console.log(tacheStore.liensTaches);
            setLocalLiensTaches(tacheStore.liensTaches);
            majRender(tacheStore.liensTaches!);
        })
        setLocalSelectedOption(props.selectedOption);
    }, [listAllTaches])
    

    return (
        <>
            <Space
                direction="vertical"
                size="middle"
                style={{
                    display: 'flex',
                }}
            >
                <CreerTache majRender={majRender} />
                <FiltrerTaches majRender={majRender} setAfficherSupprimes={setAfficherSupprimes} />
                
                <List
                    itemLayout="horizontal"
                    dataSource={localLiensTaches}
                    renderItem={(item, index) => (
                        <div style={{ border: "1px " + (item.estSupprime ? "dashed " : "solid ") + categorieItems.find(c => c.label == item.tache.categorie)["color"], padding: "10px", marginBottom: "10px", borderRadius: "5px", cursor: item.estSupprime ? "not-allowed" : "default " }}>
                            <List.Item
                                actions={[
                                    item.estSupprime ?
                                        <MenuTroisPoints
                                            actions={[
                                                () => restoreTache(item.id)
                                                .then(() => {
                                                    listAllTaches(afficherSupprimes)
                                                    .then(() => {
                                                        majRender(tacheStore.liensTaches!);
                                                    })
                                                })]}
                                            items={['Restaurer']}
                                        />
                                        : <MenuTroisPoints
                                            actions={[
                                                () => handleDetailler(item.id),
                                                () => deleteTache(item.tache.id)
                                                .then(() => {
                                                    listAllTaches(afficherSupprimes)
                                                    .then(() => {
                                                        majRender(tacheStore.liensTaches!);
                                                    })
                                                })
                                            ]}
                                            items={['Modifier','Supprimer']}
                                        />
                                ]}
                            >
                            <List.Item.Meta
                                    avatar={
                                        <Space direction="vertical">
                                            <WarningOutlined style={{ color: criticiteItems.find(c => c.label == item.tache.criticite)["color"] }} />
                                            {item.tache.statut == "EnCours" ?
                                                <LockOutlined style={{ color: "red" }} />
                                                : item.tache.statut == "EnAttente" ?
                                                    < ClockCircleOutlined style={{ color: "darkOrange" }} />
                                                    : item.tache.statut == "Termine" ?
                                                        <CheckOutlined style={{ color: "green" }} />
                                                        : <></>}
                                        </Space>}
                                    title={<a onClick={() => item.estSupprime ? null : handleDetailler(item.id)} style={{ cursor: item.estSupprime ? "not-allowed" : "pointer" }}>{item.tache.statut == "Brouillon" ? <><em style={{color:"gray"}}>{item.tache.titre}</em></> : item.tache.titre}</a>}
                                    description={<p onClick={() => item.estSupprime ? null : handleDetailler(item.id)} style={{ cursor: item.estSupprime ? "not-allowed" : "pointer" }}>{item.tache.statut == "Brouillon" ? <em>{item.tache.description}</em> : item.tache.description}</p>}     
                            />
                                <Divider type="vertical" />
                                <div style={{ width: "200px" }}>{item.tache.type}</div>
                                <Divider type="vertical" />
                                <div style={{ width: "200px" }}>
                                    {users[item.creationUserId] != undefined ? users[item.creationUserId] : item.creationUserId}
                                    <br />
                                    {item.creationDate.substr(0, 10)}
                                </div>
                            </List.Item>
                        </div>
                    )}
                />
            </Space>
            <ModalTache majRender={majRender} setLocalLienTache={setLocalLienTache} afficherSupprimes={afficherSupprimes} lienTache={tacheStore.lienTache} openModal={open} setOpenModal={setOpen} />
        </>
    );
});
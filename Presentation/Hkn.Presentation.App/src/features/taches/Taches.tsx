/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, ClockCircleOutlined, EllipsisOutlined, LockOutlined, WarningOutlined } from '@ant-design/icons';
import { Divider, Dropdown, List, Space } from 'antd';
import { observer } from 'mobx-react-lite';
import { useEffect, useState } from 'react';
import { LienTache } from '../../app/models/taches/LienTache';
import { useStore } from '../../app/stores/Store';
import CreerTache from './CreerTache';
import FiltrerTaches from './FiltrerTaches';
import ModalTache from './ModalTache';

interface IMyProps { selectedOption: string, }


const categorieColors = {
    Production: "gold",
    Comptabilite: "grey",
    Gestion: "blue",
    Avenant: "green",
    Courtier: "purple",
    Nominative: "orange",
    Sinistre: "red"

};

const categorieItems = [
    {
        label: 'Production',
        value: 'Production',
        key: 'Production',
        icon: <span style={{
            height: "15px",
            width: "15px",
            backgroundColor: categorieColors["Production"],
            borderRadius: "50%",
            display: "inline-block"
        }}></span>//<WarningOutlined style={{ color: "lightblue" }} />,
    },
    {
        label: 'Comptabilite',
        value: 'Comptabilite',
        key: 'Comptabilite',
        icon: <span style={{
            height: "15px",
            width: "15px",
            backgroundColor: categorieColors["Comptabilite"],
            borderRadius: "50%",
            display: "inline-block"
        }}></span>//<WarningOutlined style={{ color: "gold" }} />,
    },
    {
        label: 'Gestion',
        value: 'Gestion',
        key: 'Gestion',
        icon: <span style={{
            height: "15px",
            width: "15px",
            backgroundColor: categorieColors["Gestion"],
            borderRadius: "50%",
            display: "inline-block"
        }}></span>//<WarningOutlined style={{ color: "orange" }} />,
    },
    {
        label: 'Avenant',
        value: 'Avenant',
        key: 'Avenant',
        icon: <span style={{
            height: "15px",
            width: "15px",
            backgroundColor: categorieColors["Avenant"],
            borderRadius: "50%",
            display: "inline-block"
        }}></span>//<WarningOutlined style={{ color: "red" }} />,
    },
    {
        label: 'Courtier',
        value: 'Courtier',
        key: 'Courtier',
        icon: <span style={{
            height: "15px",
            width: "15px",
            backgroundColor: categorieColors["Courtier"],
            borderRadius: "50%",
            display: "inline-block"
        }}></span>//<WarningOutlined style={{ color: "red" }} />,
    },
    {
        label: 'Nominative',
        value: 'Nominative',
        key: 'Nominative',
        icon: <span style={{
            height: "15px",
            width: "15px",
            backgroundColor: categorieColors["Nominative"],
            borderRadius: "50%",
            display: "inline-block"
        }}></span>//<WarningOutlined style={{ color: "red" }} />,
    },
    {
        label: 'Sinistre',
        value: 'Sinistre',
        key: 'Sinistre',
        icon: <span style={{
            height: "15px",
            width: "15px",
            backgroundColor: categorieColors["Sinistre"],
            borderRadius: "50%",
            display: "inline-block"
        }}></span>//<WarningOutlined style={{ color: "red" }} />,
    },
];

const criticiteColors = {
    Normal: "lightblue",
    Important: "orange",
    Critique: "red",
};

const criticiteItems = [
    {
        label: 'Normal',
        value: 'Normal',
        key: 'Normal',
        icon: <WarningOutlined style={{ color: criticiteColors["Normal"] }} />,
    },
    {
        label: 'Important',
        value: 'Important',
        key: 'Important',
        icon: <WarningOutlined style={{ color: criticiteColors["Important"] }} />,
    },
    {
        label: 'Critique',
        value: 'Critique',
        key: 'Critique',
        icon: <WarningOutlined style={{ color: criticiteColors["Critique"] }} />,
    },
];

const typeItems = [
    {
        label: 'Etude',
        value: 'Etude',
        key: 'Etude',
        //icon: <EyeOutlined style={{ color: "#800020" }} />,
    },
    {
        label: 'Relance',
        value: 'Relance',
        key: 'Relance',
        //icon: <EyeOutlined style={{ color: "#DB7093" }} />,
    },
    {
        label: 'MiseEnDemeure',
        value: 'MiseEnDemeure',
        key: 'MiseEnDemeure',
        //icon: <EyeOutlined style={{ color: "#002D62" }} />,
    },
    {
        label: 'RejetPrelevement',
        value: 'RejetPrelevement',
        key: 'RejetPrelevement',
        //icon: <EyeOutlined style={{ color: "#0066b2" }} />,
    },
    {
        label: 'Impaye',
        value: 'Impaye',
        key: 'Impaye',
        //icon: <EyeOutlined style={{ color: "#5072A7" }} />,
    },
    {
        label: 'Resiliation',
        value: 'Resiliation',
        key: 'Resiliation',
        //icon: <EyeOutlined style={{ color: "#6CB4EE" }} />,
    },
    {
        label: 'RemiseEnVigueur',
        value: 'RemiseEnVigueur',
        key: 'RemiseEnVigueur',
        //icon: <EyeOutlined style={{ color: "#6CB4EE" }} />,
    },
    {
        label: 'Administratif',
        value: 'Administratif',
        key: 'Administratif',
        //icon: <EyeOutlined style={{ color: "#6CB4EE" }} />,
    },
    {
        label: 'Information',
        value: 'Information',
        key: 'Information',
        //icon: <EyeOutlined style={{ color: "#6CB4EE" }} />,
    },
    {
        label: 'Rappel',
        value: 'Rappel',
        key: 'Rappel',
        //icon: <EyeOutlined style={{ color: "#6CB4EE" }} />,
    },
    {
        label: 'Reclamation',
        value: 'Reclamation',
        key: 'Reclamation',
        //icon: <EyeOutlined style={{ color: "#6CB4EE" }} />,
    },
];

const statutItems = [
    {
        label: 'Brouillon',
        value: 'Brouillon',
        key: 'Brouillon',
    },
    {
        label: 'Publie',
        value: 'Publie',
        key: 'Publie',
    },
    {
        label: 'En Cours',
        value: 'EnCours',
        key: 'EnCours',
    },
    {
        label: 'En Attente',
        value: 'EnAttente',
        key: 'EnAttente',
    },
    {
        label: 'Termine',
        value: 'Termine',
        key: 'Termine',
    },
];

const userIds = {
    "3fa85f64-5717-4562-b3fc-2c963f66afa6": "Jaques",
    "01eea2bd-89f8-4d7b-92cd-1fce8ddd7208": "Daniel",
    "5169e99e-28a5-4d37-c5f0-08dc91d72b61": "Harry",
    "562c1772-06aa-4121-b8cb-692fb72f7229": "Cover",
    "076193ee-adc0-4c1d-8f85-2e9ac8c5a047": "Jean",
    "0beafe91-5fa7-4883-b9b2-3db519260eba": "Peuplu"
};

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
        /*
        const cols = [];
        for (let i = 0; i < liens.length; i++) {
            cols.push(
                <Col key={i.toString()} span={6}>
                    <AfficherTache idTache={liens[i].id} afficherSupprimes={afficherSupprimes} isDeleted={liens[i].estSupprime} functionMaj={majRender} categorieItems={categorieItems} categorieColors={categorieColors} typeItems={typeItems} criticiteItems={criticiteItems} />
                </Col>,
            );
        }
        setColumns(cols);*/
        setLocalLiensTaches(liens);
    }

    function handleDetailler(id) {
        loadTache(id)
            .then(() => {
                console.log(tacheStore.liensTaches);
                setLocalLienTache(tacheStore.lienTache);
                setOpen(true);
                //setModalTache(<ModalTache functionMaj={majRender} setLocalLienTache={setLocalLienTache} afficherSupprimes={afficherSupprimes} lienTache={tacheStore.lienTache} openModal={open} setOpenModal={setOpen} categorieItems={categorieItems} categorieColors={categorieColors} typeItems={typeItems} criticiteItems={criticiteItems} criticiteColors={criticiteColors} userIds={userIds} />);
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
                <CreerTache majRender={majRender} categorieItems={categorieItems} categorieColors={categorieColors} typeItems={typeItems} criticiteItems={criticiteItems}/>
                <FiltrerTaches majRender={majRender} setAfficherSupprimes={setAfficherSupprimes} categorieItems={categorieItems} categorieColors={categorieColors} typeItems={typeItems} criticiteItems={criticiteItems} statutItems={statutItems} />
                
                <List
                    itemLayout="horizontal"
                    dataSource={localLiensTaches}
                    renderItem={(item, index) => (
                        <div
                            style={{
                                border: "1px " + (item.estSupprime ? "dashed " : "solid ") + categorieColors[item.tache.categorie], padding: "10px", marginBottom: "10px", borderRadius: "5px", cursor: item.estSupprime ? "not-allowed" : "default " }}
                            //onClick={() => handleDetailler(item.id)}
                        >
                            <List.Item
                            actions={[
                                <Dropdown
                                    placement="top"
                                    dropdownRender={
                                        (menus: ReactNode) => (
                                            <Space direction='vertical' style={{ background: "white", border: "solid lightgray 1px", padding: "10px", borderRadius: "10px" }}>
                                                {item.estSupprime ?
                                                    <a style={{ color: "black" }} onMouseEnter={(e) => e.currentTarget.style.fontWeight = "bold"} onMouseLeave={(e) => e.currentTarget.style.fontWeight = "normal"} onClick={() =>
                                                        restoreTache(item.id)
                                                        .then(() => {
                                                            listAllTaches(afficherSupprimes)
                                                            .then(() => {
                                                                majRender(tacheStore.liensTaches!);
                                                            })
                                                        })}
                                                    >
                                                        Restaurer
                                                    </a>
                                                    : <>
                                                        <a style={{ color: "black" }} onMouseEnter={(e) => e.currentTarget.style.fontWeight = "bold"} onMouseLeave={(e) => e.currentTarget.style.fontWeight = "normal"} onClick={() => handleDetailler(item.id)}>
                                                            Modifier
                                                        </a>
                                                        <a style={{ color: "black" }} onMouseEnter={(e) => e.currentTarget.style.fontWeight = "bold"} onMouseLeave={(e) => e.currentTarget.style.fontWeight = "normal"} onClick={() => {
                                                            deleteTache(item.tache.id)
                                                            .then(() => {
                                                                listAllTaches(afficherSupprimes)
                                                                .then(() => {
                                                                    majRender(tacheStore.liensTaches!);
                                                                    //setToDelete(false);
                                                                })
                                                            })
                                                        }}>
                                                            Supprimer
                                                        </a>
                                                    </>
                                                }                                                
                                            </Space>
                                    ) }>
                                    <a>
                                        <EllipsisOutlined />
                                    </a>
                                </Dropdown>
                            ]}
                        >
                            <List.Item.Meta
                                    avatar={
                                        <Space direction="vertical">
                                            <WarningOutlined style={{ color: criticiteColors[item.tache.criticite] }} />
                                            {item.tache.statut == "EnCours" ?
                                                <LockOutlined style={{ color: "red" }} />
                                                : item.tache.statut == "EnAttente" ?
                                                    < ClockCircleOutlined style={{ color: "darkOrange" }} />
                                                    : item.tache.statut == "Termine" ?
                                                        <CheckOutlined style={{ color: "green" }} />
                                                        : <></>}
                                        </Space>}
                                    title={<a onClick={() => item.estSupprime ? null : handleDetailler(item.id)} style={{ cursor: item.estSupprime ? "not-allowed" : "pointer" }}>{item.tache.statut == "Brouillon" ? <em>{item.tache.titre}</em> : item.tache.titre}</a>}
                                    description={<p onClick={() => item.estSupprime ? null : handleDetailler(item.id)} style={{ cursor: item.estSupprime ? "not-allowed" : "pointer" }}>{item.tache.statut == "Brouillon" ? <em>{item.tache.description}</em> : item.tache.description}</p>}
                                    
                            />
                                <Divider type="vertical" />
                                <div style={{ width: "200px" }}>{item.tache.type}</div>
                                <Divider type="vertical" />
                                <div style={{ width: "200px" }}>{userIds[item.tache.personneAffecteeId]}</div>
                            </List.Item>
                        </div>
                    )}
                />
            </Space>
            <ModalTache majRender={majRender} setLocalLienTache={setLocalLienTache} afficherSupprimes={afficherSupprimes} lienTache={tacheStore.lienTache} openModal={open} setOpenModal={setOpen} categorieItems={categorieItems} categorieColors={categorieColors} typeItems={typeItems} criticiteItems={criticiteItems} criticiteColors={criticiteColors} userIds={userIds} />
        </>
    );
});
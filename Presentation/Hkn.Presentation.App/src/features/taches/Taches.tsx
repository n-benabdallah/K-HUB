/* eslint-disable react-refresh/only-export-components */
import { Avatar, Button, Col, Divider, Dropdown, List, Modal, Skeleton, Space } from 'antd';
import { observer } from 'mobx-react-lite';
import { ReactElement, useEffect, useState } from 'react';
import { LienTache } from '../../app/models/taches/LienTache';
import { useStore } from '../../app/stores/Store';
import AfficherTache from './AfficherTache';
import CreerTache from './CreerTache';
import FiltrerTaches from './FiltrerTaches';
import { EllipsisOutlined, WarningOutlined } from '@ant-design/icons';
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

const itemsPersonne = ({
    group1: undefined,
    group2: ["3FA85F64-5717-4562-B3FC-2C963F66AFA6".toLowerCase(), "Jaques"],
    group3: ["01eea2bd-89f8-4d7b-92cd-1fce8ddd7208", "Daniel"],
    group4: ["5169E99E-28A5-4D37-C5F0-08DC91D72B61".toLowerCase(), "Harry"],
    group5: ["562c1772-06aa-4121-b8cb-692fb72f7229", "Cover"],
    group6: ["076193ee-adc0-4c1d-8f85-2e9ac8c5a047", "Jean"],
    group7: ["0beafe91-5fa7-4883-b9b2-3db519260eba", "Peuplu"]
});

export default observer(function TachesList(props: IMyProps) {
    const { tacheStore } = useStore();
    const { loadTache, updateTache, deleteTache, listAllTaches } = tacheStore;
    const [localLiensTaches, setLocalLiensTaches] = useState(tacheStore.liensTaches);
    const [localLienTache, setLocalLienTache] = useState(tacheStore.liensTaches);
    const [localSelectedOption, setLocalSelectedOption] = useState(props.selectedOption);
    const [columns, setColumns] = useState([]);
    const [afficherSupprimes, setAfficherSupprimes] = useState(false);
    const [loading, setLoading] = useState(false);
    const [open, setOpen] = useState(false);
    const [modalTache, setModalTache] = useState<ReactElement>();

    
    if (props.selectedOption != localSelectedOption) {
        listAllTaches(false)
            .then(() => {
                setLocalLiensTaches(tacheStore.liensTaches);
                majRender(tacheStore.liensTaches!);
            })
        setLocalSelectedOption(props.selectedOption);
    }

    function majRender(liens: LienTache[]) {
        const cols = [];
        for (let i = 0; i < liens.length; i++) {
            cols.push(
                <Col key={i.toString()} span={6}>
                    <AfficherTache idTache={liens[i].id} afficherSupprimes={afficherSupprimes} isDeleted={liens[i].estSupprime} functionMaj={majRender} categorieItems={categorieItems} categorieColors={categorieColors} typeItems={typeItems} criticiteItems={criticiteItems} />
                </Col>,
            );
        }
        setColumns(cols);
    }

    function handleDetailler(id) {
        loadTache(id)
            .then(() => {
                console.log(tacheStore.liensTaches);
                setLocalLienTache(tacheStore.lienTache);
                setOpen(true);
                setModalTache(<ModalTache functionMaj={majRender} afficherSupprimes={afficherSupprimes} lienTache={tacheStore.lienTache} openModal={open} setOpenModal={setOpen} categorieItems={categorieItems} categorieColors={categorieColors} typeItems={typeItems} criticiteItems={criticiteItems} criticiteColors={criticiteColors} />);
                
            })
    }

    //function close() {
    //    setOpen(false);
    //}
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
                <CreerTache functionMaj={majRender} categorieItems={categorieItems} categorieColors={categorieColors} typeItems={typeItems} criticiteItems={criticiteItems} />
                <FiltrerTaches functionMaj={majRender} setAfficherSupprimes={setAfficherSupprimes} categorieItems={categorieItems} categorieColors={categorieColors} typeItems={typeItems} criticiteItems={criticiteItems} />
                
                <List
                    itemLayout="horizontal"
                    dataSource={localLiensTaches}
                    renderItem={(item, index) => (
                        <List.Item
                            actions={[
                                <Dropdown
                                    dropdownRender={
                                        (menus: ReactNode) => (
                                            <Space direction='vertical' style={{ background: "white", border: "solid lightgray 1px", padding: "10px", borderRadius: "10px" }}>
                                                <a style={{ color: "black" }} onMouseEnter={(e) => e.currentTarget.style.fontWeight = "bold"} onMouseLeave={(e) => e.currentTarget.style.fontWeight = "normal"} onClick={() => handleDetailler(item.id)}>
                                                    Detailler
                                                </a>
                                                <a style={{ color: "black" }} onMouseEnter={(e) => e.currentTarget.style.fontWeight = "bold"} onMouseLeave={(e) => e.currentTarget.style.fontWeight = "normal"} onClick={(e) => console.log("oui")}>
                                                    Modifier
                                                </a>
                                                <a style={{ color: "black" }} onMouseEnter={(e) => e.currentTarget.style.fontWeight = "bold"} onMouseLeave={(e) => e.currentTarget.style.fontWeight = "normal"} onClick={() => {
                                                    deleteTache(item.tache.id)
                                                    .then(() => {
                                                        listAllTaches(afficherSupprimes) // faire passer le bool afficheSupprime
                                                            .then(() => {
                                                                majRender(tacheStore.liensTaches!);
                                                                //setToDelete(false);
                                                            })
                                                    })
                                                }}>
                                                    Supprimer
                                                </a>
                                            </Space>
                                    ) }>
                                    <a>
                                        <EllipsisOutlined />
                                    </a>
                                </Dropdown>
                            ]}
                        >
                            <List.Item.Meta
                                //avatar={<Avatar />}
                                title={<a onClick={() => handleDetailler(item.id)}>{item.tache.titre}</a>}
                                description={item.tache.description}
                            />
                            <Divider type="vertical" />
                            <div style={{ width: "150px" }}>{item.tache.statut}</div>
                            <Divider type="vertical" />
                            <div style={{ width: "150px" }}>{item.tache.criticite}</div>
                            <Divider type="vertical" />
                            <div style={{ width: "150px" }}>{item.tache.type}</div>
                            <Divider type="vertical" />
                            <div style={{ width: "150px" }} >{item.tache.categorie}</div>
                            <Divider type="vertical" />
                            <div style={{ width: "150px" }}>{item.tache.personneAffecteeId}</div>
                        </List.Item>
                    )}
                />
            </Space>
            {modalTache}
        </>
    );
});
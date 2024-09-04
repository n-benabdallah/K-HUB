/* eslint-disable react-refresh/only-export-components */
import { Col, Space } from 'antd';
import { observer } from 'mobx-react-lite';
import { useEffect, useState } from 'react';
import { LienTache } from '../../app/models/taches/LienTache';
import { useStore } from '../../app/stores/Store';
import AfficherTache from './AfficherTache';
import CreerTache from './CreerTache';
import FiltrerTaches from './FiltrerTaches';
import { WarningOutlined } from '@ant-design/icons';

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


const criticiteItems = [
    {
        label: 'Normal',
        value: 'Normal',
        key: 'Normal',
        icon: <WarningOutlined style={{ color: "lightblue" }} />,
    },
    {
        label: 'Important',
        value: 'Important',
        key: 'Important',
        icon: <WarningOutlined style={{ color: "orange" }} />,
    },
    {
        label: 'Critique',
        value: 'Critique',
        key: 'Critique',
        icon: <WarningOutlined style={{ color: "red" }} />,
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

export default observer(function TachesList(props: IMyProps) {
    const { tacheStore } = useStore();
    const { listAllTaches } = tacheStore;
    const [localLiensTaches, setLocalLiensTaches] = useState(tacheStore.liensTaches);
    const [localSelectedOption, setLocalSelectedOption] = useState(props.selectedOption);
    const [columns, setColumns] = useState([]);
    const [afficherSupprimes, setAfficherSupprimes] = useState(false);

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
                {columns}
            </Space>
        </>
    );
});
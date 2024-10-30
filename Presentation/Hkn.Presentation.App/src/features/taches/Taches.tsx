/* eslint-disable react-refresh/only-export-components */
import { Button, Space } from 'antd';
import { observer } from 'mobx-react-lite';
import { useEffect, useState } from 'react';
import { LienTache } from '../../app/models/taches/LienTache';
import { useStore } from '../../app/stores/Store';
import CreerTache from './CreerTache';
import FiltrerTaches from './FiltrerTaches';
import ModalTache from './ModalTache';
import ListeTaches from './ListeTaches';
import { MinusOutlined, PlusOutlined } from '@ant-design/icons';

export default observer(function Taches(coucheMetier, coucheMetierId ) {
    const { tacheStore } = useStore();
    const { filtrerTachesFeature } = tacheStore;
    const [localLiensTaches, setLocalLiensTaches] = useState(tacheStore.liensTaches);
    const [afficherSupprimes, setAfficherSupprimes] = useState(false);
    const [open, setOpen] = useState(false);
    const [creationTache, setCreationTache] = useState(false);

    function majRender(liens: LienTache[]) {
        setLocalLiensTaches(liens);
    }

    useEffect(() => {
        filtrerTachesFeature("CoucheMetierId=" + coucheMetierId + "&CoucheMetier=" + coucheMetier + "&InclureSupprime=" + false)
        .then(() => {
            console.log(tacheStore.liensTaches);
            setLocalLiensTaches(tacheStore.liensTaches);
            majRender(tacheStore.liensTaches!);
        })
    }, [filtrerTachesFeature])
    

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
                {creationTache ?
                    <CreerTache majRender={majRender} afficherSupprimes={afficherSupprimes} coucheMetier={coucheMetier} coucheMetierId={coucheMetierId} />
                    : undefined
                }
                <FiltrerTaches majRender={majRender} setAfficherSupprimes={setAfficherSupprimes} coucheMetier={coucheMetier} coucheMetierId={coucheMetierId} />
                <ListeTaches majRender={majRender} localLiensTaches={localLiensTaches} setOpen={setOpen} afficherSupprimes={afficherSupprimes} coucheMetier={coucheMetier} coucheMetierId={coucheMetierId} />
            </Space>
            <ModalTache majRender={majRender} afficherSupprimes={afficherSupprimes} coucheMetier={coucheMetier} coucheMetierId={coucheMetierId} lienTache={tacheStore.lienTache} openModal={open} setOpenModal={setOpen} />
        </>
    );
});
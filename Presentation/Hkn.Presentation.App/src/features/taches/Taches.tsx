/* eslint-disable react-refresh/only-export-components */
import { Space } from 'antd';
import { observer } from 'mobx-react-lite';
import { useEffect, useState } from 'react';
import { LienTache } from '../../app/models/taches/LienTache';
import { useStore } from '../../app/stores/Store';
import CreerTache from './CreerTache';
import FiltrerTaches from './FiltrerTaches';
import ModalTache from './ModalTache';
import ListeTaches from './ListeTaches';

interface IMyProps { selectedOption: string, }

export default observer(function Taches(props: IMyProps) {
    const { tacheStore } = useStore();
    const { listAllTaches } = tacheStore;
    const [localLiensTaches, setLocalLiensTaches] = useState(tacheStore.liensTaches);
    //const [localLienTache, setLocalLienTache] = useState(tacheStore.liensTaches);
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
                <ListeTaches majRender={majRender} localLiensTaches={localLiensTaches} setOpen={setOpen} afficherSupprimes={afficherSupprimes} />
            </Space>
            <ModalTache majRender={majRender} afficherSupprimes={afficherSupprimes} lienTache={tacheStore.lienTache} openModal={open} setOpenModal={setOpen} />
        </>
    );
});
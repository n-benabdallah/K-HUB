/* eslint-disable react-refresh/only-export-components */
import { WarningOutlined } from '@ant-design/icons';
import { useSortable } from '@dnd-kit/sortable';
import { CSS } from '@dnd-kit/utilities';
import { Badge, Collapse } from 'antd';
import { observer } from "mobx-react-lite";
import { useState, useEffect } from 'react';
import ReturnDiv from '../../composants/commun/ReturnDiv';
import { categorieItems } from '../../services/models/taches/TacheCategorieEnum';
import { criticiteItems } from '../../services/models/taches/TacheCriticiteEnum';
import { useStore } from '../../services/stores/Store';

interface IMyProps {
    idTache: string, 
    key: string,
    isDeleted: boolean
}

export default observer(function ListItemTache(props: IMyProps) {

    const { tacheStore } = useStore();
    const { recupererTacheFeature } = tacheStore;
    const id = props.idTache;
    const [localTache, setLocalTache] = useState(tacheStore.tache);
    const [activeKey, setActiveKey] = useState<string[]>([]);
    //const [personneAffecteeId, setPersonneAffecteeId] = useState(tacheStore.tache?.personneAffecteeId)
    const [titre, setTitre] = useState(tacheStore.tache?.titre);
    const [description, setDescription] = useState(tacheStore.tache?.description);
    //const [statut, setStatut] = useState(tacheStore.tache?.statut);
    const [criticite, setCriticite] = useState(tacheStore.tache?.criticite);
    const [type, setType] = useState(tacheStore.tache?.type);
    const [categorie, setCategorie] = useState(tacheStore.tache?.categorie);

    const {
        attributes,
        listeners,
        setNodeRef,
        transform,
        transition
    } = useSortable({ id: props.idTache });

    const itemStyle = {
        transform: CSS.Transform.toString(transform),
        transition,
        display: "flex",
        alignItems: "center",
        paddingLeft: 5,
        borderRadius: 5,
        marginBottom: 5,
        userSelect: "none",
        cursor: "grab",
        boxSizing: "border-box",
        position: "sticky",
        zIndex:"2"
    };

    const items = [
        {
            key: props.idTache,
            label: <>
                <WarningOutlined style={{ color: criticiteItems.find(c => c.label == criticite) != undefined ? criticiteItems.find(c => c.label == criticite)!["color"] : "black" }} />
                {localTache?.publicationDate.toString().substr(0, 10)}
                < br />
                {titre}
            </>,
            children: <p>{description}</p>,
            showArrow: false,
        },
    ];

    useEffect(() => {
        if (id)
            recupererTacheFeature(id)
                .then(() => {
                    console.log(tacheStore.tache);
                    setLocalTache(tacheStore.tache);
                    setTitre(tacheStore.tache?.titre);
                    setDescription(tacheStore.tache?.description);
                    setCriticite(tacheStore.tache?.criticite);
                    setType(tacheStore.tache?.type);
                    setCategorie(tacheStore.tache?.categorie);
                })

    }, [id, recupererTacheFeature])

    return (
        <ReturnDiv
            content={
                <div style={itemStyle} ref={setNodeRef} {...attributes} {...listeners} onDoubleClick={() => { setActiveKey([props.idTache]); console.log(activeKey) }} onMouseLeave={() => setActiveKey([])}>
                    <Badge.Ribbon text={type} color={categorieItems.find(c => c.label == categorie) != undefined ? categorieItems.find(c => c.label == categorie)!["color"] : "black"}>
                        <Collapse items={items} activeKey={activeKey} style={{ width: "290px", borderColor: categorieItems.find(c => c.label == categorie) != undefined ? categorieItems.find(c => c.label == categorie)!["color"] : "black" }} />
                    </Badge.Ribbon>
                </div>
            }
        />
    );
});
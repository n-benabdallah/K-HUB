/* eslint-disable react-refresh/only-export-components */
import { WarningOutlined } from '@ant-design/icons';
import { useSortable } from '@dnd-kit/sortable';
import { CSS } from '@dnd-kit/utilities';
import { Badge, Collapse } from 'antd';
import { observer } from "mobx-react-lite";
import { useEffect, useState } from "react";
import { useStore } from "../../app/stores/Store";



interface IMyProps { key: string, idTache: string, isDeleted: boolean }

export default observer(function ListItemTache(props: IMyProps) {

    const { tacheStore } = useStore();
    const { loadTache } = tacheStore;
    const id = props.idTache;
    const [isDeleted, setIsDeleted] = useState(props.isDeleted);
    const [toDelete, setToDelete] = useState(false);
    const [localTache, setLocalTache] = useState(tacheStore.tache);
    const [activeKey, setActiveKey] = useState([]);
    const [personneAffecteeId, setPersonneAffecteeId] = useState(tacheStore.tache?.personneAffecteeId)
    const [titre, setTitre] = useState(tacheStore.tache?.titre);
    const [description, setDescription] = useState(tacheStore.tache?.description);
    const [statut, setStatut] = useState(tacheStore.tache?.statut);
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
        width: "300px",
        position: "sticky",
        zIndex:"2"
    };
    /*
    const typeColor = {
        Etude: "pink",
        Relance: "cyan",
        MiseEnDemeure: "orange",
        RejetPrelevement: "red",
        Impaye: "gold",
        Resiliation: "purple",
        RemiseEnVigueur: "geekblue",
        Administratif: "Default",
        Information: "gray",
        Rappel: "lime",
        Reclamation: "yellow"
    };*/

    const categorieColor = {
        Production: "gold",
        Comptabilite: "grey",
        Gestion: "blue",
        Avenant: "green",
        Courtier: "purple",
        Nominative: "orange",
        Sinistre: "red"
    };

    const criticiteColor = {
        Normal: "lightblue",
        Important: "orange",
        Critique: "red"
    };

    const items = [
        {
            key: props.idTache,
            label: <><WarningOutlined style={{ color: criticiteColor[criticite] }} /> {localTache?.publicationDate.substr(0,10)} < br /> { titre }</>,
            children: <p>{description}</p>,
            showArrow: false,
        },
    ];

    useEffect(() => {
        if (id)
            loadTache(id)
                .then(() => {
                    console.log(tacheStore.tache);
                    setLocalTache(tacheStore.tache);
                    setPersonneAffecteeId(tacheStore.tache?.personneAffecteeId);
                    setTitre(tacheStore.tache?.titre);
                    setDescription(tacheStore.tache?.description);
                    setStatut(tacheStore.tache?.statut);
                    setCriticite(tacheStore.tache?.criticite);
                    setType(tacheStore.tache?.type);
                    setCategorie(tacheStore.tache?.categorie);
                    setIsDeleted(props.isDeleted);
                })

    }, [id, loadTache])

    return (
        <div style={itemStyle} ref={setNodeRef} {...attributes} {...listeners} onDoubleClick={(e) => { setActiveKey([props.idTache]); console.log(activeKey)}} onMouseLeave={() => setActiveKey([])}>
            <Badge.Ribbon text={type} color={categorieColor[categorie]}>
                <Collapse items={items} activeKey={activeKey} style={{ width: "290px", borderColor: categorieColor[categorie] }} />
            </Badge.Ribbon>
        </div>
    );
});
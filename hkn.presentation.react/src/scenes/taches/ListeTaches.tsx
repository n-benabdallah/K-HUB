/* eslint-disable react-refresh/only-export-components */
import { WarningOutlined } from "@ant-design/icons";
import { Divider, List, Space } from "antd";
import { observer } from "mobx-react-lite";
import MenuTroisPoints from "../../composants/commun/MenuTroisPoints";
import ReturnDiv from "../../composants/commun/ReturnDiv";
import { LienTache, FiltrerLienTacheCommand } from "../../services/models/taches/LienTache";
import { LienTacheCoucheMetierEnum } from "../../services/models/taches/LienTacheCoucheMetierEnum";
import { categorieItems } from "../../services/models/taches/TacheCategorieEnum";
import { criticiteItems } from "../../services/models/taches/TacheCriticiteEnum";
import { statutItems, TacheStatutEnum } from "../../services/models/taches/TacheStatutEnum";
import { users } from "../../services/models/Users";
import { useStore } from "../../services/stores/Store";

interface IMyProps {
    liensTaches: LienTache[] | undefined, setLiensTaches: (arg0: LienTache[] | undefined) => void,
    handleDetailClick: () => void,
    handleChangeClick: () => void,
    coucheMetierId: string,
    coucheMetier: string | LienTacheCoucheMetierEnum,
    afficherSupprimes: boolean,
    actionsDisabeled: boolean
}

export default observer(function ListeTaches(props: IMyProps) {
    const { tacheStore } = useStore();
    const { recupererTacheFeature, supprimerTacheFeature, filtrerLiensTachesFeature, restaurerTacheFeature } = tacheStore;

    function handleDetailler(id: string) {
        recupererTacheFeature(id)
            .then(() => {
                console.log(tacheStore.liensTaches);
                props.handleDetailClick();
            })
    }

    function handleModifier(id: string) {
        recupererTacheFeature(id)
            .then(() => {
                console.log(tacheStore.liensTaches);
                props.handleChangeClick();
            })
    }

    const handleRestaurer = (id: string) => {
        restaurerTacheFeature(id)
            .then(() => {
                const tacheFiltre = new FiltrerLienTacheCommand();
                tacheFiltre.coucheMetierId = props.coucheMetierId;
                tacheFiltre.coucheMetier = props.coucheMetier;
                tacheFiltre.inclureSupprime = props.afficherSupprimes;
                filtrerLiensTachesFeature(tacheFiltre)
                    .then(() => {
                        props.setLiensTaches(tacheStore.liensTaches);
                    })
            })
    }

    const handleSupprimer = (id: string) => {
        supprimerTacheFeature(id)
            .then(() => {
                const tacheFiltre = new FiltrerLienTacheCommand();
                tacheFiltre.coucheMetierId = props.coucheMetierId;
                tacheFiltre.coucheMetier = props.coucheMetier;
                tacheFiltre.inclureSupprime = props.afficherSupprimes;
                filtrerLiensTachesFeature(tacheFiltre)
                    .then(() => {
                        props.setLiensTaches(tacheStore.liensTaches);
                    })
            })
    }

    return (
        <ReturnDiv
            content={
                <List
                    itemLayout="horizontal"
                    dataSource={props.liensTaches}
                    renderItem={(item: LienTache) => (
                        <List.Item
                            style={{ borderLeft: "2px " + (item.estSupprime ? "dashed " : "solid ") + categorieItems.find(c => c.label == item.tache.categorie)!["color"], padding: "1%", cursor: item.estSupprime ? "not-allowed" : "default " }}
                            actions={[
                                !props.actionsDisabeled || props.actionsDisabeled == undefined ?
                                    (item.estSupprime ?
                                        <MenuTroisPoints
                                            actions={[
                                                () => handleRestaurer(item.id)
                                            ]}
                                            items={['Restaurer']}
                                        />
                                        : <MenuTroisPoints
                                            actions={[
                                                () => handleDetailler(item.id),
                                                () => handleModifier(item.id),
                                                () => handleSupprimer(item.tache.id)
                                            ]}
                                            items={['Detailler', 'Modifier', 'Supprimer']}
                                        />)
                                    : undefined
                            ]}
                        >
                            <List.Item.Meta
                                avatar={
                                    <Space direction="vertical">
                                        <WarningOutlined style={{ color: criticiteItems.find(c => c.label == item.tache.criticite)!["color"] }} />
                                        {statutItems.find(e => e.label == item.tache.statut)?.logo}
                                    </Space>}
                                title={
                                    <a onClick={() => item.estSupprime ? null : handleDetailler(item.id)}
                                        style={{ cursor: item.estSupprime ? "not-allowed" : "pointer" }}
                                    >
                                        {item.tache.statut == TacheStatutEnum.Brouillon ?
                                            <><em style={{ color: "gray" }}>{item.tache.titre}</em></>
                                            : item.tache.titre
                                        }
                                    </a>
                                }
                                description={
                                    <p onClick={() => item.estSupprime ? null : handleDetailler(item.id)}
                                        style={{ cursor: item.estSupprime ? "not-allowed" : "pointer" }}
                                    >
                                        {item.tache.statut == TacheStatutEnum.Brouillon ?
                                            <em>{item.tache.description}</em>
                                            : item.tache.description}
                                    </p>
                                }
                            />
                            <Divider type="vertical" />
                            <div style={{ width: "15%" }}>{item.tache.type}</div>
                            <Divider type="vertical" />
                            <div style={{ width: "15%" }}>
                                {users[item.creationUserId] != undefined ? users[item.creationUserId] : item.creationUserId}
                                <br />
                                {item.creationDate.toString().substr(0, 10)}
                            </div>
                        </List.Item>
                    )}
                />
            }
        />
    );
});
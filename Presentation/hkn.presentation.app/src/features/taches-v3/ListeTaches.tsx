import { CheckOutlined, ClockCircleOutlined, LockOutlined, WarningOutlined } from "@ant-design/icons";
import { Divider, List, Space } from "antd";
import { LienTache } from "../../app/models/taches/LienTache";
import { categorieItems } from '../../app/models/taches/TacheCategorie';
import { criticiteItems } from '../../app/models/taches/TacheCriticite';
import { users } from '../../app/models/Users';
import { useStore } from "../../app/stores/Store";
import MenuTroisPoints from "../composants/MenuTroisPoints";

export default function ListeTaches({ majRender, localLiensTaches, handleDetailClick, handleChangeClick, afficherSupprimes, coucheMetier, coucheMetierId }) {
    const { tacheStore } = useStore();
    const { recupererTacheFeature, supprimerTacheFeature, filtrerTachesFeature, restaurerTacheFeature } = tacheStore;

    function handleDetailler(id) {
        recupererTacheFeature(id)
        .then(() => {
            console.log(tacheStore.liensTaches);
            handleDetailClick();
        })
    }

    function handleModifier(id) {
        recupererTacheFeature(id)
        .then(() => {
            console.log(tacheStore.liensTaches);
            handleChangeClick();
        })
    }

    return (
        <List
            itemLayout="horizontal"
            dataSource={localLiensTaches}
            renderItem={(item: LienTache, index) => (
                <div style={{ border: "1px " + (item.estSupprime ? "dashed " : "solid ") + categorieItems.find(c => c.label == item.tache.categorie)["color"], padding: "10px", marginBottom: "10px", borderRadius: "5px", cursor: item.estSupprime ? "not-allowed" : "default " }}>
                    <List.Item
                        actions={[
                            item.estSupprime ?
                                <MenuTroisPoints
                                    actions={[
                                        () => restaurerTacheFeature(item.id)
                                        .then(() => {
                                            filtrerTachesFeature("CoucheMetierId=" + coucheMetierId + "&CoucheMetier=" + coucheMetier + "&InclureSupprime=" + afficherSupprimes)
                                            .then(() => {
                                                majRender(tacheStore.liensTaches!);
                                            })
                                        })]}
                                    items={['Restaurer']}
                                />
                                : <MenuTroisPoints
                                    actions={[
                                        () => handleDetailler(item.id),
                                        () => handleModifier(item.id),
                                        () => supprimerTacheFeature(item.tache.id)
                                        .then(() => {
                                            filtrerTachesFeature("CoucheMetierId=" + coucheMetierId + "&CoucheMetier=" + coucheMetier + "&InclureSupprime=" + afficherSupprimes)
                                            .then(() => {
                                                majRender(tacheStore.liensTaches!);
                                            })
                                        })
                                    ]}
                                    items={['Detailler', 'Modifier', 'Supprimer']}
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
                            title={<a onClick={() => item.estSupprime ? null : handleDetailler(item.id)} style={{ cursor: item.estSupprime ? "not-allowed" : "pointer" }}>{item.tache.statut == "Brouillon" ? <><em style={{ color: "gray" }}>{item.tache.titre}</em></> : item.tache.titre}</a>}
                            description={<p onClick={() => item.estSupprime ? null : handleDetailler(item.id)} style={{ cursor: item.estSupprime ? "not-allowed" : "pointer" }}>{item.tache.statut == "Brouillon" ? <em>{item.tache.description}</em> : item.tache.description}</p>}
                        />
                        <Divider type="vertical" />
                        <div style={{ width: "15%" }}>{item.tache.type}</div>
                        <Divider type="vertical" />
                        <div style={{ width: "15%" }}>
                            {users[item.creationUserId] != undefined ? users[item.creationUserId] : item.creationUserId}
                            <br />
                            {item.creationDate.substr(0, 10)}
                        </div>
                    </List.Item>
                </div>
            )}
        />
    );
}
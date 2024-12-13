import { WarningOutlined } from "@ant-design/icons";
import { Divider, List, Space } from "antd";
import { users } from '../../app/models/Users';
import { LienNote } from "../../app/models/notes/LienNote";
import { noteCriticiteItems } from '../../app/models/notes/NoteCriticite';
import { useStore } from "../../app/stores/Store";
import MenuTroisPoints from '../composants/MenuTroisPoints';

interface IMyProps { majRender: (liens: LienNote[]) => void, localLiensNotes: LienNote[] | undefined, handleChangeClick, afficherSupprimes: boolean, coucheMetier: string, coucheMetierId: string | undefined }

export default function ListeNotes(props: IMyProps) {
    const { noteStore } = useStore();
    const { recupererNoteFeature, supprimerNoteFeature, filtrerNotesFeature, restaurerNoteFeature } = noteStore;

    function handleDetailler(id : string) {
        recupererNoteFeature(id)
        .then(() => {
            console.log(noteStore.liensNotes);
            props.handleChangeClick();
        })
    }

    return (
        <List
            itemLayout="horizontal"
            dataSource={props.localLiensNotes}
            renderItem={(item: LienNote) => (
                <div style={{ border: "1px lightgray " + (item.estSupprime ? "dashed " : "solid "), padding: "10px", marginBottom: "10px", borderRadius: "5px", cursor: item.estSupprime ? "not-allowed" : "default " }}>
                    <List.Item
                        actions={[
                            item.estSupprime ?
                                <MenuTroisPoints
                                    actions={[
                                        () => restaurerNoteFeature(item.id)
                                            .then(() => {
                                                filtrerNotesFeature("coucheMetierId=" + props.coucheMetierId + "&coucheMetier=" + props.coucheMetier + "&InclureSupprime=" + (props.afficherSupprimes == undefined ? false : props.afficherSupprimes))
                                                .then(() => {
                                                    props.majRender(noteStore.liensNotes!);
                                                })
                                            })]}
                                    items={['Restaurer']} />
                                : <MenuTroisPoints
                                    actions={[
                                        () => handleDetailler(item.id),
                                        () => supprimerNoteFeature(item.note.id)
                                        .then(() => {
                                            filtrerNotesFeature("coucheMetierId=" + props.coucheMetierId + "&coucheMetier=" + props.coucheMetier + "&InclureSupprime=" + (props.afficherSupprimes == undefined ? false : props.afficherSupprimes))
                                            .then(() => {
                                                props.majRender(noteStore.liensNotes!);
                                            })
                                        })
                                    ]}
                                    items={['Modifier', 'Supprimer']}
                                />
                        ]}
                    >
                        <List.Item.Meta
                            avatar={
                                <Space direction="vertical">
                                    <WarningOutlined style={{ color: noteCriticiteItems.find(c => c.label == item.note.criticite)["color"] }} />
                                </Space>}
                            title={<a onClick={() => item.estSupprime ? null : handleDetailler(item.id)} style={{ cursor: item.estSupprime ? "not-allowed" : "pointer", fontWeight: "normal" }}>{item.note.statut == "Brouillon" ? <><em style={{ color: "gray" }}>{item.note.commentaire}</em></> : item.note.commentaire}</a>}
                        />
                        <Divider type="vertical" />
                        <div style={{ width: "15%" }}>{item.note.visibilite}</div>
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
import { WarningOutlined } from "@ant-design/icons";
import { Divider, List, Space } from "antd";
import { users } from '../../app/models/Users';
import { FiltrerLienNoteCommand, LienNote } from "../../app/models/notes/LienNote";
import { noteCriticiteItems } from '../../app/models/notes/NoteCriticiteEnum';
import { useStore } from "../../app/stores/Store";
import MenuTroisPoints from '../composants/MenuTroisPoints';
import ReturnDiv from "../composants/ReturnDiv";
import { NoteStatutEnum } from "../../app/models/notes/NoteStatutEnum";

interface IMyProps {
    liensNotes: LienNote[] | undefined, setLiensNotes: ((arg0: LienNote[] | undefined) => void),
    coucheMetierId: string | undefined,
    coucheMetier: string, 
    handleChangeClick: (() => void),
    afficherSupprimes: boolean,
    actionsDisabeled: boolean
}

export default function ListeNotes(props: IMyProps) {
    const { noteStore } = useStore();
    const { recupererNoteFeature, supprimerNoteFeature, filtrerLiensNotesFeature, restaurerNoteFeature } = noteStore;

    function handleDetailler(id : string) {
        recupererNoteFeature(id)
            .then(() => {
                console.log(noteStore.liensNotes);
                if (!props.actionsDisabeled)
                    props.handleChangeClick();
            })
    }

    return (
        <ReturnDiv
            content={
                <List
                    itemLayout="horizontal"
                    dataSource={props.liensNotes}
                    renderItem={(item: LienNote) => (
                        <List.Item
                            style={{ borderLeft: "2px lightgray " + (item.estSupprime ? "dashed " : "solid "), padding: "1%", cursor: item.estSupprime ? "not-allowed" : "default " }}
                            actions={[
                                !props.actionsDisabeled || props.actionsDisabeled == undefined ?
                                    (item.estSupprime ?
                                        <MenuTroisPoints
                                            actions={[
                                                () => restaurerNoteFeature(item.id)
                                                    .then(() => {
                                                        const LienNoteFiltre = new FiltrerLienNoteCommand();
                                                        LienNoteFiltre.coucheMetierId = props.coucheMetierId;
                                                        LienNoteFiltre.coucheMetier = props.coucheMetier;
                                                        LienNoteFiltre.inclureSupprime = props.afficherSupprimes == undefined ? false : props.afficherSupprimes;
                                                        filtrerLiensNotesFeature(LienNoteFiltre)
                                                            .then(() => {
                                                                props.setLiensNotes(noteStore.liensNotes);
                                                            })
                                                    })
                                            ]}
                                            items={['Restaurer']} />
                                        : <MenuTroisPoints
                                            actions={[
                                                () => handleDetailler(item.id),
                                                () => supprimerNoteFeature(item.note.id)
                                                    .then(() => {
                                                        const LienNoteFiltre = new FiltrerLienNoteCommand();
                                                        LienNoteFiltre.coucheMetierId = props.coucheMetierId;
                                                        LienNoteFiltre.coucheMetier = props.coucheMetier;
                                                        LienNoteFiltre.inclureSupprime = props.afficherSupprimes == undefined ? false : props.afficherSupprimes;
                                                        filtrerLiensNotesFeature(LienNoteFiltre)
                                                            .then(() => {
                                                                props.setLiensNotes(noteStore.liensNotes);
                                                            })
                                                    })
                                            ]}
                                            items={['Modifier', 'Supprimer']}
                                        />
                                    )
                                    : undefined
                            ]}
                        >
                            <List.Item.Meta
                                avatar={
                                    <Space direction="vertical">
                                        <WarningOutlined style={{ color: noteCriticiteItems.find(c => c.label == item.note.criticite)!["color"] }} />
                                    </Space>
                                }
                                title={
                                    <a onClick={() => item.estSupprime ? null : handleDetailler(item.id)} style={{ cursor: item.estSupprime ? "not-allowed" : "pointer", fontWeight: "normal" }}>
                                        {item.note.statut == NoteStatutEnum.Brouillon ? <><em style={{ color: "gray" }}>{item.note.commentaire}</em></> : item.note.commentaire}
                                    </a>
                                }
                            />
                            <Divider type="vertical" />
                            <div style={{ width: "15%" }}>{item.note.visibilite}</div>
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
}
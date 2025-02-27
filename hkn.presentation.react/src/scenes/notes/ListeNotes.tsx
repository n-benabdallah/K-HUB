import { WarningOutlined } from "@ant-design/icons";
import { Divider, List, Space } from "antd";
import MenuTroisPoints from "../../composants/commun/MenuTroisPoints";
import ReturnDiv from "../../composants/commun/ReturnDiv";
import { LienNote, FiltrerLienNoteCommand } from "../../services/models/notes/LienNote";
import { noteCriticiteItems } from "../../services/models/notes/NoteCriticiteEnum";
import { NoteStatutEnum } from "../../services/models/notes/NoteStatutEnum";
import { users } from "../../services/models/Users";
import { useStore } from "../../services/stores/Store";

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

    const handleRestaurer = (id: string) => {
        restaurerNoteFeature(id)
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
    }

    const handleSupprimer = (id: string) => {
        supprimerNoteFeature(id)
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
                                                () => handleRestaurer(item.id)
                                            ]}
                                            items={['Restaurer']} />
                                        : <MenuTroisPoints
                                            actions={[
                                                () => handleDetailler(item.id),
                                                () => handleSupprimer(item.note.id)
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
                                    <a onClick={() => item.estSupprime ? null : handleDetailler(item.id)}
                                        style={{ cursor: item.estSupprime ? "not-allowed" : "pointer", fontWeight: "normal" }}
                                    >
                                        {item.note.statut == NoteStatutEnum.Brouillon ?
                                            <><em style={{ color: "gray" }}>{item.note.commentaire}</em></>
                                            : item.note.commentaire
                                        }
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
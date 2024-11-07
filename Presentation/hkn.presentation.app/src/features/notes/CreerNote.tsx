/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, DeleteOutlined } from '@ant-design/icons';
import { Button, Form, Input, message, Radio, Space } from 'antd';
import { observer } from 'mobx-react-lite';
import { SetStateAction, useState } from 'react';
import { LienNote } from '../../app/models/notes/LienNote';
import { CreerNoteCommand } from '../../app/models/notes/Note';
import { noteCriticiteItems } from '../../app/models/notes/NoteCriticite';
import { noteVisibiliteItems } from '../../app/models/notes/NoteVisibilite';
import { useStore } from '../../app/stores/Store';
import DropdownSelect from '../composants/DropdownSelect';

const { TextArea } = Input;

interface IMyProps { majRender: (liens: LienNote[]) => void, afficherSupprimes : boolean, coucheMetier : string, coucheMetierId : string | undefined }
export default observer(function CreerNote (props: IMyProps) {
    const { noteStore } = useStore();
    const { creerNoteFeature, filtrerNotesFeature } = noteStore;

    const [statut, setStatut] = useState("brouillon");
    const [visibilite, setVisibilite] = useState("Interne");
    const [criticite, setCriticite] = useState("Normal");
    const [commentaire, setCommentaire] = useState("");
    const [coucheMetier, setCoucheMetier] = useState(props.coucheMetier); // TODO : Passer par useParams? ou par les propriétés? ou par noteStore? 
    const [coucheMetierId, setCoucheMetierId] = useState(props.coucheMetierId);
    const [module, setModule] = useState("ModuleNotes");

    
    const handleCriticiteMenuClick = (e: { key: SetStateAction<string>; }) => {
        //setCriticite(e.key);
        setCriticite(e);
        message.info('Vous avez selectionne le niveau de criticite ' + e);
    };

    const handleVisibiliteMenuClick = (e: { key: SetStateAction<string>; }) => {
        //setVisibilite(e.key);
        setVisibilite(e);
        message.info('Vous avez selectionne le niveau de visibilite ' + e);
    };
    
    const handleCommentaireChange = (event: React.ChangeEvent<HTMLTextAreaElement>) => {
        setCommentaire(event.currentTarget.value);
    }

    const creerNote = () => {
        const command = new CreerNoteCommand();
        command.statut = statut;
        command.visibilite = visibilite;
        command.criticite = criticite;
        command.commentaire = commentaire;
        command.publicationDate = null;
        command.coucheMetier = coucheMetier;
        command.coucheMetierId = coucheMetierId;
        command.module = module;

        creerNoteFeature(command)
            .then(() => {
                filtrerNotesFeature("coucheMetierId=" + props.coucheMetierId + "&coucheMetier=" + props.coucheMetier + "&InclureSupprime=" + props.afficherSupprimes)
                .then(() => {
                    props.majRender(noteStore.liensNotes!);
                });

                resetFormulaire();
            });
    }

    const resetFormulaire = () => {
        setStatut("brouillon");
        setVisibilite("Interne");
        setCriticite("Normal");
        setCommentaire("");
    }

    return (
        <>
            <Form
                name="layout-multiple-horizontal"
                layout="horizontal"
                style={{
                    maxWidth: 800,
                    border: "1px solid lightGray",
                    borderRadius: "10px",
                    padding: "10px",
                    marginBottom: "10px"
                }}
                labelCol={{
                    span: 4,
                }}
                wrapperCol={{
                    span: 24,
                }}
            >
                <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'right' }}>
                    <Form.Item>
                        <Radio.Group
                            value={statut}
                            onChange={(e) => setStatut(e.target.value)}
                        >
                            <Radio.Button value="brouillon">Brouillon</Radio.Button>
                            <Radio.Button value="publie">Publier</Radio.Button>
                        </Radio.Group>
                    </Form.Item>
                    <Form.Item>
                        <Button type={statut == "brouillon" ? "dashed" : "default"} shape="circle" style={{ borderColor: statut == "brouillon" ? "lightgreen" : "green" }} onClick={creerNote}>
                            <CheckOutlined style={{ color: statut == "brouillon" ? "lightgreen" : "green" }} />
                        </Button>
                    </Form.Item>
                    <Form.Item>
                        <Button danger shape="circle" onClick={resetFormulaire}>
                            <Space> 
                                <DeleteOutlined />
                            </Space>
                        </Button>
                    </Form.Item>
                </Space>
                <Space wrap direction="horizontal" style={{ width: '100%', justifyContent: 'right' }}>
                    <Form.Item>
                        <DropdownSelect element={criticite} value={criticite} items={noteCriticiteItems} onclick={handleCriticiteMenuClick} allowclear={false} />
                    </Form.Item>
                    <Form.Item>
                        <DropdownSelect element={visibilite} value={visibilite} items={noteVisibiliteItems} onclick={handleVisibiliteMenuClick} allowclear={false} />
                    </Form.Item>
                </Space>
                <Form.Item>
                    <TextArea placeholder="Commentaire" showCount maxLength={200} rows={4} onChange={handleCommentaireChange} value={commentaire} />
                </Form.Item>
            </Form>
        </>
    );
});
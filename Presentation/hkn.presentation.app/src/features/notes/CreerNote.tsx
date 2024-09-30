/* eslint-disable react-refresh/only-export-components */
import { CheckOutlined, DeleteOutlined, DownOutlined } from '@ant-design/icons';
import { Button, Dropdown, Form, Input, message, Radio, Space } from 'antd';
import { observer } from 'mobx-react-lite';
import { SetStateAction, useState } from 'react';
import { LienNote } from '../../app/models/notes/LienNote';
import { CreerNoteCommand } from '../../app/models/notes/Note';
import { useStore } from '../../app/stores/Store';
import { criticiteItems } from '../../app/models/notes/NoteCriticite'
import { visibiliteItems } from '../../app/models/notes/NoteVisibilite'

const { TextArea } = Input;

interface IMyProps { functionMaj: (liens: LienNote[]) => void }
export default observer(function NoteCreate(props: IMyProps) {

    const { noteStore } = useStore();
    const { creerNoteFeature, listAllNotes } = noteStore;

    const [statut, setStatut] = useState("brouillon");
    const [visibilite, setVisibilite] = useState("Interne");
    const [criticite, setCriticite] = useState("Normal");
    const [commentaire, setCommentaire] = useState("");
    //const [coucheMetier, setCoucheMetier] = useState("Dossier"); // TODO : Passer par useParams? ou par les propriétés? ou par noteStore? 
    //const [coucheMetierId, setCoucheMetierId] = useState("");
    //const [module, setModule] = useState("ModuleNotes");

    
    const handleCriticiteMenuClick = (e: { key: SetStateAction<string>; }) => {
        setCriticite(e.key);
        message.info('Vous avez selectionne le niveau de criticite ' + e.key);
    };
    const criticiteMenuProps = {
        items: criticiteItems,
        onClick: handleCriticiteMenuClick,
    };

    const handleVisibiliteMenuClick = (e: { key: SetStateAction<string>; }) => {
        setVisibilite(e.key);
        message.info('Vous avez selectionne le niveau de visibilite ' + e.key);
    };
    const visibiliteMenuProps = {
        items: visibiliteItems,
        onClick: handleVisibiliteMenuClick,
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
        command.coucheMetier = "Dossier";
        command.coucheMetierId = "17390F27-0707-4F04-808D-08DC91D72B4E";
        command.module = "ModuleNotes";

        creerNoteFeature(command)
            .then(() => {
                listAllNotes(false)
                    .then(() => {
                        props.functionMaj(noteStore.liensNotes!);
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
                            <Dropdown menu={criticiteMenuProps}>
                                <Button value={criticite}>
                                    <Space>
                                        {criticite}
                                        <DownOutlined />
                                    </Space>
                                </Button>
                            </Dropdown>
                        </Form.Item>
                        <Form.Item>
                            <Dropdown menu={visibiliteMenuProps}>
                                <Button value={visibilite}>
                                    <Space>
                                        {visibilite}
                                        <DownOutlined />
                                    </Space>
                                </Button>
                            </Dropdown>
                        </Form.Item>
                    </Space>
                <Form.Item>
                    <TextArea placeholder="Commentaire" showCount maxLength={200} rows={4} onChange={handleCommentaireChange} value={commentaire} />
                </Form.Item>
            </Form>
        </>
    );
});
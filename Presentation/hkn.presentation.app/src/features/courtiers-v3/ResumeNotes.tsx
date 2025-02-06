/* eslint-disable react-refresh/only-export-components */
import { Typography } from "antd";
import { observer } from "mobx-react-lite";
import { LienNote } from "../../app/models/notes/LienNote";
import FooterDiv from "../composants/FooterDiv";
import ReturnDiv from "../composants/ReturnDiv";
import ListeNotes from "../notes-v3/ListeNotes";

interface IMyProps {
    liensNotes: LienNote[] | undefined, setLiensNotes : ((arg0: LienNote[] | undefined) => void),
    setActiveKey: (arg0: string) => void,
    actionsDisabeled: boolean
}
const nbNotesAffichees = 3;

export default observer(function ResumeNotes(props: IMyProps) {

    return (
        <ReturnDiv 
            content= {
                <FooterDiv
                    content={
                        <>
                            <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap', color: "black" }}>
                                <div>
                                    {props.liensNotes != undefined ? props.liensNotes.length + " notes associees" : "0 notes associees"}
                                </div>
                            </Typography.Title>
                            <div style={{ paddingLeft: "10px", paddingRight: "10px" }}>
                                {props.liensNotes != undefined && props.liensNotes.length > 0 ?
                                    <ListeNotes
                                        liensNotes={props.liensNotes?.slice(-nbNotesAffichees)} setLiensNotes={props.setLiensNotes}
                                        coucheMetierId={""}
                                        coucheMetier={""}
                                        handleChangeClick={() => null}
                                        afficherSupprimes={false}
                                        actionsDisabeled={props.actionsDisabeled}
                                    />
                                    : <div>Aucune note associee</div>
                                }
                            </div>
                        </>
                    }
                    footer={<a onClick={() => props.setActiveKey("6")} style={{ display: "flex", flexDirection: "column", justifyContent: "flex-end" }}>voir plus</a>}
                    distance={"3%"}
                />
            }
        />
    );
});
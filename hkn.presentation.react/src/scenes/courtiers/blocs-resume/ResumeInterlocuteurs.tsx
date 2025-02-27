/* eslint-disable react-refresh/only-export-components */
import { Typography } from "antd";
import { observer } from "mobx-react-lite";
import FooterDiv from "../../../composants/commun/FooterDiv";
import ReturnDiv from "../../../composants/commun/ReturnDiv";
import { Interlocuteur } from "../../../services/models/courtiers/interlocuteurs/Interlocuteur";

interface IMyProps {
    representantLegal: Interlocuteur | undefined,
    interlocuteurs: Interlocuteur[],
    setActiveKey: (arg0: string) => void
}

export default observer(function ResumeAgenceInterlocuteurs(props: IMyProps) {

    return (
        <ReturnDiv 
            content= {
                <FooterDiv
                    content={
                        <>
                            <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap', color: "black" }}>
                                <div>
                                    {props.representantLegal != undefined ? props.representantLegal.civilite + " " + props.representantLegal.nom : "Non renseigne"}
                                </div>
                                <div>
                                    + {props.interlocuteurs != undefined && props.interlocuteurs.length > 0 ? props.interlocuteurs.length - 1 : 0} collaborateur{props.interlocuteurs?.length == 2 ? "" : "s"}
                                </div>
                            </Typography.Title>
                        </>
                    }
                    footer={<a onClick={() => props.setActiveKey("3")}>voir plus</a>}
                    distance={"3%"}
                />
            }
        />
    );
});
/* eslint-disable react-refresh/only-export-components */
import { Typography } from "antd";
import { observer } from "mobx-react-lite";
import { LienTache } from "../../../../services/models/taches/LienTache";
import FooterDiv from "../../../commun/FooterDiv";
import ReturnDiv from "../../../commun/ReturnDiv";
import ListeTaches from "../../../taches/composants/ListeTaches";

interface IMyProps {
    liensTaches: LienTache[] | undefined, setLiensTaches: (arg0: LienTache[] | undefined) => void,
    setActiveKey: (arg0: string) => void,
    actionsDisabeled: boolean
}
const nbTachesAffichees = 2;

export default observer(function ResumeTaches(props: IMyProps) {

    return (
        <ReturnDiv 
            content= {
                <FooterDiv
                    content={
                        <>
                            <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap', color: "black" }}>
                                <div>{props.liensTaches != undefined ? props.liensTaches.length + " taches associees" : "0 taches associees"}</div>
                            </Typography.Title>
                            <div>
                                {props.liensTaches != undefined && props.liensTaches.length > 0 ?
                                    <ListeTaches
                                        liensTaches={props.liensTaches?.slice(-nbTachesAffichees)} setLiensTaches={props.setLiensTaches}
                                        handleDetailClick={() => null}
                                        handleChangeClick={() => null}
                                        coucheMetierId={""}
                                        coucheMetier={""}
                                        afficherSupprimes={false}
                                        actionsDisabeled={props.actionsDisabeled}
                                    />
                                    : <div>Aucune tache associee</div>
                                }
                            </div>
                        </>
                    }
                    footer={<a onClick={() => props.setActiveKey("7")}>voir plus</a>}
                    distance={"3%"}
                />
            }
        /> 
    );
});
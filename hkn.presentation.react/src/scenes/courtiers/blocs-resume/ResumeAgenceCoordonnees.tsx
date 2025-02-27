/* eslint-disable react-refresh/only-export-components */
import { CopyOutlined } from "@ant-design/icons";
import { Typography } from "antd";
import { observer } from "mobx-react-lite";
import FooterDiv from "../../../composants/commun/FooterDiv";
import ReturnDiv from "../../../composants/commun/ReturnDiv";
import { AgenceEmail } from "../../../services/models/courtiers/agences/AgenceEmail";
import { AgenceTelephone } from "../../../services/models/courtiers/agences/AgenceTelephone";


interface IMyProps {
    email: AgenceEmail,
    telephone: AgenceTelephone,
    setActiveKey: (arg0: string) => void
}

export default observer(function ResumeAgenceCoordonnees(props: IMyProps) {

    return (
        <ReturnDiv 
            content= {
                <FooterDiv
                    content={
                        <>
                            <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap', color: "black" }}>
                                <div>
                                    {props.email?.adresseMail != undefined ?
                                        <>
                                            {props.email?.adresseMail}
                                            <CopyOutlined onClick={() => navigator.clipboard.writeText(props.email?.adresseMail == undefined ? "" : props.email?.adresseMail)} />
                                        </>
                                        : "Non renseigne"
                                    }
                                </div>
                                <div>
                                    {props.telephone?.numeroTelephone != undefined ?
                                        <>
                                            {props.telephone?.numeroTelephone}
                                            <CopyOutlined onClick={() => navigator.clipboard.writeText(props.telephone?.numeroTelephone == undefined ? "" : props.telephone?.numeroTelephone)} />
                                        </>
                                        : "Non renseigne"
                                    }
                                </div>
                            </Typography.Title>
                        </>
                    }
                    footer={<a onClick={() => props.setActiveKey("4")}>voir plus</a>}
                    distance={"3%"}
                />
            }
        />
    );
});
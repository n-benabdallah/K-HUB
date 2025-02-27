/* eslint-disable react-refresh/only-export-components */
import { CopyOutlined, HomeOutlined } from "@ant-design/icons";
import { Typography } from "antd";
import { observer } from "mobx-react-lite";
import FooterDiv from "../../../composants/commun/FooterDiv";
import ReturnDiv from "../../../composants/commun/ReturnDiv";
import { Agence } from "../../../services/models/courtiers/agences/Agence";

interface IMyProps {
    displayAgence: Agence | undefined,
    setActiveKey: (arg0: string) => void
}

export default observer(function ResumeAgence(props: IMyProps) {
    return (
        <ReturnDiv 
            content= {
                <FooterDiv
                    content={
                        <>
                            <HomeOutlined onClick={() => props.setActiveKey("1")} />
                            <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap', color: "black" }}>
                                {/*
                                props.displayAgence?.id
                                <CopyOutlined onClick={() => navigator.clipboard.writeText(props.displayAgence?.id == undefined ? "" : props.displayAgence?.id)} />
                                */}       
                                <div>
                                    {props.displayAgence?.nomCommercial != undefined ?
                                        props.displayAgence?.nomCommercial
                                        : props.displayAgence?.raisonSociale
                                    }
                                </div>

                                <div>
                                    {props.displayAgence?.orias != undefined ?
                                        <>
                                            {props.displayAgence?.orias}
                                            <CopyOutlined onClick={() => navigator.clipboard.writeText(props.displayAgence?.orias == undefined ? "" : props.displayAgence?.orias)} />
                                        </>
                                        : "Orias non renseigne"
                                    }
                                </div>
                            </Typography.Title>
                        </>
                    }
                    footer={<a onClick={() => props.setActiveKey("2")}>voir plus</a>}
                    distance={"3%"}
                />
            }
        />
    );
});
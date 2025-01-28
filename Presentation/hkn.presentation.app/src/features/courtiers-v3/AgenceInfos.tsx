/* eslint-disable react-refresh/only-export-components */
import { EditOutlined } from "@ant-design/icons";
import { DescriptionsProps, Flex } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { Agence } from "../../app/models/courtiers/agences/Agence";
import { AgenceCoordonneesPostales } from "../../app/models/courtiers/agences/AgenceCoordonneesPostales";
import { AgenceEmail } from "../../app/models/courtiers/agences/AgenceEmail";
import { AgenceTelephone } from "../../app/models/courtiers/agences/AgenceTelephone";
import { Interlocuteur } from "../../app/models/courtiers/interlocuteurs/Interlocuteur";
import Pappers from '../../assets/pappers-logo.svg';
import Societe from '../../assets/societe-logo.svg';
import ActionButton from "../composants/ActionButton";
import InfoCopiable from "../composants/InfoCopiable";

interface IMyProps { agence: Agence, coordonneesPostales: AgenceCoordonneesPostales, representantLegal: Interlocuteur, setChange, email: AgenceEmail, telephone: AgenceTelephone }

export default observer(function AgenceInfos(props: IMyProps) {
    const [boutonAction, setBoutonAction] = useState(false);
    const items: DescriptionsProps["items"] = [
        {
            key: "1",
            label: "Raison sociale",
            children: <InfoCopiable info={props.agence?.raisonSociale} />
        },
        {
            key: "2",
            label: "ORIAS",
            children: <InfoCopiable info={props.agence?.orias} />
        },
        {
            key: "3",
            label: "SIREN",
            children:
                <Flex>
                    <InfoCopiable info={props.agence?.siren} />
                    <a href={"https://www.pappers.fr/entreprise/" + props.agence?.siren} target="_blank"><img src={Pappers} width="15px" style={{ marginLeft: "5px" }} /></a>
                    <a href={"https://www.societe.com/cgi-bin/search?champs=" + props.agence?.siren} target="_blank"><img src={Societe} width="15px" style={{ marginLeft: "5px" }} /></a>
                </Flex>

        },
        {
            key: "4",
            label: "Dirigeant",
            children: <InfoCopiable info={props.representantLegal?.civilite + " " + props.representantLegal?.nom} />
        },
        {
            key: "5",
            label: "Capital",
            children: <InfoCopiable info={props.agence?.capitalSocial} />
        },
        {
            key: "6",
            label: "RCS",
            children: <InfoCopiable info={props.agence?.rcs} />
        },
        {
            key: "7",
            label: "Email",
            children: <InfoCopiable info={props.email?.adresseMail} />
        },
        {
            key: "8",
            label: "Telephone",
            children: <InfoCopiable info={props.telephone?.numeroTelephone} />
        },
        {
            key: "9",
            label: "Adresse",
            children: <InfoCopiable info={props.coordonneesPostales?.adresse} />
        },
    ];

    const handleChangeClick = () => {
        props.setChange(true);
    }

    return (
        <>

                {/*//<Descriptions*/}
                {/*//    title="Informations generales"*/}
                {/*//    extra={*/}
                {/*//        <Button shape="circle" style={{ borderColor: "darkorange" }} onClick={() => handleChangeClick()}>*/}
                {/*//            <EditOutlined style={{ color: "darkorange" }} />*/}
                {/*//        </Button>}*/}
                {/*//    items={items}*/}
                {/*///>*/}
            
            <div onMouseOver={() => setBoutonAction(true)} onMouseOut={() => setBoutonAction(false)}>
                {boutonAction ?
                    <div style={{ float: "right" }}>
                        <ActionButton shape="circle"  onClick={() => handleChangeClick()} content=<EditOutlined/> />
                    </div>
                        
                    : undefined
                }
                <div style={{ marginBottom: "8px" }}>
                    {items.map(item => (
                        <dl style={{ display: "flex", marginBottom: "-8px" }} >
                            <dd style={{ width: "100px" }}>
                                {item.label}
                            </dd>
                            <span style={{ borderRight: "solid 1px #0568b4", marginRight: "5px", marginBottom: "-5px", marginTop: "-5px" }} ></span>
                            <dt>
                                <b>{item.children}</b>
                            </dt>
                        </dl>
                    ))}
                </div>
            </div>
        </>
    );  
});
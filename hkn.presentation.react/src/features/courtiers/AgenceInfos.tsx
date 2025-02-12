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
import BoutonAction from "../composants/BoutonAction";
import InfoCopiable from "../composants/InfoCopiable";
import ReturnDiv from "../composants/ReturnDiv";
import { BoutonShape, BoutonSize } from "../composants/BoutonEnum";
import { colors } from "../../app/models/courtiers/common/GlobalTheme";

interface IMyProps {
    agence: Agence | undefined,
    coordonneesPostales: AgenceCoordonneesPostales | undefined,
    representantLegal: Interlocuteur | undefined,
    email: AgenceEmail | undefined,
    telephone: AgenceTelephone | undefined,
    setChange: (arg0: boolean) => void,
}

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
        //{
        //    key: "7",
        //    label: "Email",
        //    children: <InfoCopiable info={props.email?.adresseMail} />
        //},
        //{
        //    key: "8",
        //    label: "Telephone",
        //    children: <InfoCopiable info={props.telephone?.numeroTelephone} />
        //},
        {
            key: "7",
            label: "Adresse",
            children: <InfoCopiable info={props.coordonneesPostales?.adresse} />
        },
    ];

    const handleChangeClick = () => {
        props.setChange(true);
    }

    return (
        <ReturnDiv
            content={
                <div onMouseOver={() => setBoutonAction(true)} onMouseOut={() => setBoutonAction(false)}>
                    {boutonAction ?
                        <div style={{ float: "right" }}>
                            <BoutonAction shape={BoutonShape.circle} size={BoutonSize.default} onClick={() => handleChangeClick()} content={<EditOutlined />} />
                        </div>

                        : undefined
                    }
                    <div style={{ marginBottom: "2%" }}>
                        {items.map(item => (
                            <dl style={{ display: "flex", marginBottom: "-1%" }} >
                                <dd style={{ minWidth: "100px" }}>
                                    {item.label}
                                </dd>
                                <span style={{ borderRight: "solid 1px", borderColor: colors.PrincipalBlue, marginRight: "1%", marginBottom: "-1%", marginTop: "-1%" }} ></span>
                                <dt>
                                    <b>{item.children}</b>
                                </dt>
                            </dl>
                        ))}
                    </div>
                </div>
            }
        />
    );  
});
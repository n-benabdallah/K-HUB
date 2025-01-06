/* eslint-disable react-refresh/only-export-components */
import { EditOutlined } from "@ant-design/icons";
import { Button, Descriptions, DescriptionsProps, Flex } from "antd";
import { observer } from "mobx-react-lite";
import { useState } from "react";
import { Agence } from "../../app/models/courtiers/agences/Agence";
import { Interlocuteur } from "../../app/models/courtiers/interlocuteurs/Interlocuteur";
import Pappers from '../../assets/pappers-logo.svg';
import Societe from '../../assets/societe-logo.svg';
import { AgenceCoordonneesPostales } from "../../app/models/courtiers/agences/AgenceCoordonneesPostales";

interface IMyProps { agence: Agence, coordonneesPostales: AgenceCoordonneesPostales[], representantLegal: Interlocuteur, setChange }

export default observer(function AgenceInfos(props: IMyProps) {
    const [hover, setHover] = useState(false);
    const items: DescriptionsProps["items"] = [
        {
            key: "1",
            label: "Raison sociale",
            children: props.agence?.raisonSociale
        },
        {
            key: "2",
            label: "ORIAS",
            children: props.agence?.orias
        },
        {
            key: "3",
            label: "Capital",
            children: props.agence?.capitalSocial
        },
        {
            key: "4",
            label: "Dirigeant",
            children: props.representantLegal?.civilite + " " + props.representantLegal?.nom
        },
        {
            key: "5",
            label: "SIREN",
            children:
                <>
                    {props.agence?.siren}
                    <a href={"https://www.pappers.fr/entreprise/" + props.agence?.siren} target="_blank"><img src={Pappers} width="15px" style={{ marginLeft: "5px" }} /></a>
                    <a href={"https://www.societe.com/cgi-bin/search?champs=" + props.agence?.siren} target="_blank"><img src={Societe} width="15px" style={{ marginLeft: "5px" }} /></a>
                </>

        },
        {
            key: "6",
            label: "RCS",
            children: props.agence?.rcs
        },
        {
            key: "7",
            label: "Adresse",
            children: props.coordonneesPostales != undefined ? props.coordonneesPostales.find(elem => console.log("e" + elem.id)/*elem.type == "Defaut"*/).adresse : undefined
        },
    ];

    const handleChangeClick = () => {
        props.setChange(true);
    }

    return (
        <Flex justify="center" align="center">
            <Descriptions
                title="Informations generales"
                extra={
                    <Button shape="circle" style={{ borderColor: "darkorange" }} onClick={() => handleChangeClick()}>
                        <EditOutlined style={{ color: "darkorange" }} />
                    </Button>}
                items={items}
            />
        </Flex>
    );  
});
/* eslint-disable react-refresh/only-export-components */
import { CopyOutlined } from "@ant-design/icons";
import { Typography } from "antd";
import { observer } from "mobx-react-lite";
import FooterDiv from "../../../composants/commun/FooterDiv";
import ReturnDiv from "../../../composants/commun/ReturnDiv";
import { AgenceCoordonneesBancaires } from "../../../services/models/courtiers/agences/AgenceCoordonneesBancaires";

interface IMyProps {
    coordonneesBancaires: AgenceCoordonneesBancaires,
    setActiveKey: (arg0: string) => void
}

export default observer(function ResumeAgenceCoordonneesBancaires(props: IMyProps) {

    return (
        <ReturnDiv 
            content= {
                <FooterDiv
                    content={
                        <>
                            <Typography.Title type="secondary" level={5} style={{ whiteSpace: 'nowrap', color: "black" }}>
                                <div>
                                    {props.coordonneesBancaires?.iban != undefined ?
                                        <>
                                            {(props.coordonneesBancaires?.iban.match(/.{1,4}/g))?.join(' ')}
                                            <CopyOutlined onClick={() => navigator.clipboard.writeText(props.coordonneesBancaires?.iban)} />
                                        </>
                                        : "Non renseigne"}
                                </div>
                            </Typography.Title>
                        </>
                    }
                    footer={<a onClick={() => props.setActiveKey("5")}>voir plus</a>}
                    distance={"3%"}
                />
            }
        />
    );
});
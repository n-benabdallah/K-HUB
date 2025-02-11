import { Popconfirm } from "antd";
import BoutonDanger from "./BoutonDanger";

export default function BoutonPopup({ texte, shape, size, disabled = false, content, onClick }) {

    return (
        <Popconfirm
            title={texte}
            onConfirm={onClick}
            okText="Oui"
            cancelText="Non"
        >
            <BoutonDanger shape={shape} size={size} content={content} onClick={undefined} disabled={disabled} />
        </Popconfirm>

    );
}
import { Popconfirm } from "antd";
import DangerButton from "./DangerButton";

export default function PopupButton({ texte, shape, size, disabled = false, content, onClick }) {

    return (
        <Popconfirm
            title={texte}
            onConfirm={onClick}
            okText="Oui"
            cancelText="Non"
        >
            <DangerButton shape={shape} size={size} content={content} onClick={undefined} disabled={disabled} />
        </Popconfirm>

    );
}
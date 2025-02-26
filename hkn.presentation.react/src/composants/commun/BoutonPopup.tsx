import { Button, Popconfirm } from "antd";
import { colorsEnum } from "../../services/models/courtiers/common/GlobalTheme";

export default function BoutonPopup({ texte, shape, size, disabled = false, content, onClick }) {
    return (
        <Popconfirm
            title={texte}
            onConfirm={onClick}
            okText="Oui"
            cancelText="Non"
        >
            <Button
                variant="outlined"
                color={colorsEnum.Danger}
                shape={shape}
                size={size}
                disabled={disabled}
                onClick={undefined}
            >
                {content}
            </Button>
        </Popconfirm>
    );
}
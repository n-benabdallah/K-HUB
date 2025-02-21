import { Button } from "antd";
import { colorsEnum } from "../../app/models/courtiers/common/GlobalTheme";

export default function BoutonNeutre({ shape, size, disabled = false, content, onClick }) {
    return (
        <Button
            shape={shape}
            size={size}
            disabled={disabled}
            onClick={onClick}
            color={colorsEnum.Default}
            variant="outlined"
            style={{ borderColor: colorsEnum.Default }}
        >
            {content}
        </Button>

    );
}
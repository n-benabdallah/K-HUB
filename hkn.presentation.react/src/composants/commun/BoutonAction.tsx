import { Button } from "antd";
import { colorsEnum } from "../../services/models/courtiers/common/GlobalTheme";

export default function BoutonAction({ shape, size, disabled = false, content, onClick }) {
    return (
        <Button
            variant="outlined"
            color={colorsEnum.Primary}
            shape={shape}
            size={size}
            disabled={disabled}
            onClick={onClick}
        >
            {content}
        </Button>
    );
}
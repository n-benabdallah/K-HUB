import { Button } from "antd";
import { useState } from "react";
import { colors } from "../../app/models/courtiers/common/GlobalTheme";

export default function BoutonDanger({ shape, size, disabled = false, content, onClick  }) {
    const [hover, setHover] = useState(false);

    return (
        <Button shape={shape}
            size={size}
            disabled={disabled}
            onMouseEnter={() => setHover(true)} onMouseLeave={() => setHover(false)}
            onClick={onClick}
            style={{ color: hover ? colors.BoutonDangerHover : colors.BoutonDanger, border: "solid 1px", borderColor: hover ? colors.BoutonDangerHover : colors.BoutonDanger }}
            
        >
            {content}
        </Button>

    );
}
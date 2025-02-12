import { Button } from "antd";
import { useState } from "react";
import { colors } from "../../app/models/courtiers/common/GlobalTheme";

export default function BoutonNeutre({ shape, size, disabled = false, content, onClick }) {
    const [hover, setHover] = useState(false);

    return (
        <Button shape={shape}
            size={size}
            disabled={disabled}
            onMouseEnter={() => setHover(true)} onMouseLeave={() => setHover(false)}
            onClick={onClick}
            style={{ color: hover ? colors.BoutonNeutreHover : colors.BoutonNeutre, border: "solid 1px", borderColor: hover ? colors.BoutonNeutreHover : colors.BoutonNeutre }}
        >
            {content}
        </Button>

    );
}
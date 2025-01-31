import { Button } from "antd";
import { useState } from "react";

export default function DangerButton({ shape, size, disabled = false, content, onClick }) {
    const [hover, setHover] = useState(false);

    return (
        <Button shape={shape}
            size={size}
            disabled={disabled}
            onMouseEnter={() => setHover(true)} onMouseLeave={() => setHover(false)}
            onClick={onClick}
            style={{ color: hover ? "#6d93ad" : "#0568b4", border: hover ? "#6d93ad solid 1px" : "#0568b4 solid 1px" }}
        >
            {content}
        </Button>

    );
}
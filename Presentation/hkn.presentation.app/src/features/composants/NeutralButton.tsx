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
            style={{ color: hover ? "lightgray" : "gray", border: hover ? "lightgray solid 1px" : "gray solid 1px" }}
        >
            {content}
        </Button>

    );
}
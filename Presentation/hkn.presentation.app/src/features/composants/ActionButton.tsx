import { Button } from "antd";
import { useState } from "react";

export default function DangerButton({ content, onClick, disabled = false, shape, size }) {
    const [hover, setHover] = useState(false);

    return (
        <Button shape={shape}
            size={size}
            onMouseEnter={() => setHover(true)} onMouseLeave={() => setHover(false)}
            onClick={onClick}
            style={{ color: hover ? "#6d93ad" : "#0568b4", border: hover ? "#6d93ad solid 1px" : "#0568b4 solid 1px" }}
        >
            {content}
        </Button>

    );
}
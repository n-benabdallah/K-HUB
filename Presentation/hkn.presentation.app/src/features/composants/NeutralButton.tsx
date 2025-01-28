import { Button } from "antd";
import { useState } from "react";

export default function DangerButton({ content, onClick, disabled, shape, size }) {
    const [hover, setHover] = useState(false);

    return (
        <Button shape={shape}
            size={size}
            onMouseEnter={() => setHover(true)} onMouseLeave={() => setHover(false)}
            onClick={onClick}
            style={{ color: hover ? "lightgray" : "gray", border: hover ? "lightgray solid 1px" : "gray solid 1px" }}
        >
            {content}
        </Button>

    );
}
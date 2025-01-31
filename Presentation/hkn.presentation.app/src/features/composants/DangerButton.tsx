import { Button } from "antd";
import { useState } from "react";

export default function DangerButton({ shape, size, disabled = false, content, onClick  }) {
    const [hover, setHover] = useState(false);

    return (
        <Button shape={shape}
            size={size}
            disabled={disabled}
            onMouseEnter={() => setHover(true)} onMouseLeave={() => setHover(false)}
            onClick={onClick}
            style={{ color: hover ? "#f5b362" : "darkorange", border: hover ? "#f5b362 solid 1px" : "darkorange solid 1px" }}
        >
            {content}
        </Button>

    );
}
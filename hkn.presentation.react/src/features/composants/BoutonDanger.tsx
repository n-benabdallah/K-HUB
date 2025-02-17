import { Button } from "antd";

export default function BoutonDanger({ shape, size, disabled = false, content, onClick }) {
    return (
        <Button
            shape={shape}
            size={size}
            disabled={disabled}
            onClick={onClick}
            color="danger"
            variant="outlined"
        >
            {content}
        </Button>
    );
}
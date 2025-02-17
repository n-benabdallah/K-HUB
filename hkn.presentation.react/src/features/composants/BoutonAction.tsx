import { Button } from "antd";

export default function BoutonAction({ shape, size, disabled = false, content, onClick }) {
    return (
        <Button
            variant="outlined"
            color="primary"
            shape={shape}
            size={size}
            disabled={disabled}
            onClick={onClick}

        >
            {content}
        </Button>
    );
}
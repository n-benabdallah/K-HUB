import { Button } from "antd";
import { useState } from "react";
import { useResponsive } from 'antd-style';

import { colors } from "../../app/models/courtiers/common/GlobalTheme";
import { BoutonShape, BoutonSize } from "./BoutonEnum";

interface IBoutonDanger {
    shape: BoutonShape,
    size: BoutonSize,
    disabled: boolean,
    content: string,
    onClick: () => void
}

export default function BoutonDanger2(props: IBoutonDanger) {
    return (
        <Button
            shape={props.shape}
            size={props.size}
            disabled={props.disabled}
            onClick={props.onClick}
            color="danger"
            variant="outlined"
        >
            {props.content}
        </Button>
    );
}
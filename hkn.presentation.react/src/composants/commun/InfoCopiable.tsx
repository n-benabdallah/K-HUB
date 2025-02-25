import { CopyOutlined } from "@ant-design/icons";
import { Space } from "antd";
import { useState } from "react";

export default function InfoCopiable({ info }) {
    const [hover, setHover] = useState(false);

    return (
        <Space onMouseEnter={(e) => { setHover(true); setTimeout(function () { setHover(false) }, 2000); console.log(e.target) }}>
            {info}
            {hover ?
                <div style={{ cursor: "pointer" }} onClick={() => navigator.clipboard.writeText(info)}><CopyOutlined /> </div> : undefined}
        </Space>

    );
}
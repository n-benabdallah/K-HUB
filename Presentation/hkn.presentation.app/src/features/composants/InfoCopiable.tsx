import { CopyOutlined } from "@ant-design/icons";
import { Flex, Space } from "antd";
import { useState } from "react";

export default function InfoCopiable({ info }) {
    const [hover, setHover] = useState(false);

    return (
        <Space onMouseEnter={(e) => { setHover(true); setTimeout(function () { setHover(false) }, 2000); console.log(e.target) }}
            /*onMouseOver={(e) => { setHover(true); setTimeout(function () { setHover(false) }, 2000); console.log(e.target) }}*/>
            {info}
            {hover ?
                <div style={{ cursor: "pointer" }} onClick={() => navigator.clipboard.writeText(info)}><CopyOutlined /> </div> : undefined}
        </Space>
        /*
        <div onMouseEnter={() => { setHover(true); setTimeout(function () { setHover(false)}, 2000) }}
            /*onMouseLeave={() => setHover(false)}*//*style={hover ? { fontWeight: "bold" } : {}}*//*>
            {info}
            {hover ?
                <CopyOutlined size={50} onClick={() => navigator.clipboard.writeText(info)} />
                : undefined
            }
        </div>*/

    );
}
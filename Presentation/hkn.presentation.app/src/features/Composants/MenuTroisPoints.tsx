import { EllipsisOutlined } from "@ant-design/icons";
import { Dropdown, Space } from "antd";
import { ReactNode } from "react";

export default function MenuTroisPoints({ actions, items  }) {
   return (
        <Dropdown
            placement="top"
            dropdownRender={
                (menus: ReactNode) => (
                    <Space direction='vertical' style={{ background: "white", border: "solid lightgray 1px", padding: "10px", borderRadius: "10px" }}>
                        {actions.map((action, index) => (
                            <a style={{ color: "black" }} onMouseEnter={(e) => e.currentTarget.style.fontWeight = "bold"} onMouseLeave={(e) => e.currentTarget.style.fontWeight = "normal"} onClick={action}>
                                {items[index]}
                            </a>
                        ))}
                    </Space>
                )}>
            <a>
                <EllipsisOutlined />
            </a>
        </Dropdown>
    );
}
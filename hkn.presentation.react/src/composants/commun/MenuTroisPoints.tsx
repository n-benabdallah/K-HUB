import { EllipsisOutlined } from "@ant-design/icons";
import { Dropdown, Space } from "antd";
import { colorsEnum } from "../../services/models/courtiers/common/GlobalTheme";

export default function MenuTroisPoints({ actions, items  }) {
   return (
        <Dropdown
            placement="top"
            dropdownRender={
                () => (
                    <Space direction='vertical' style={{ background: "white", border: "solid lightgray 1px", padding: "15%" }}>
                        {actions.map((action, index) => (
                            <a style={{ color: colorsEnum.PrincipalBlue }} onMouseEnter={(e) => e.currentTarget.style.fontWeight = "bold"} onMouseLeave={(e) => e.currentTarget.style.fontWeight = "normal"} onClick={action}>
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
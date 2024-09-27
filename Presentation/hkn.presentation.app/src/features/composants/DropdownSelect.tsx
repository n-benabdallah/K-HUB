import { DownOutlined } from "@ant-design/icons";
import { Button, Dropdown, Space } from "antd";

export default function DropdownSelect({ element, value, elementMenuProps }) {
    return (
        <Dropdown menu={elementMenuProps}>
            <Button value={value}>
                <Space>
                    {element}
                    <DownOutlined />
                </Space>
            </Button>
        </Dropdown>
    );
}
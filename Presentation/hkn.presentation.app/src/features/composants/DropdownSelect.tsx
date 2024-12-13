import { DownOutlined } from "@ant-design/icons";
import { Button, Dropdown, Select, Space } from "antd";

export default function DropdownSelect({ element, value, items, onclick, allowclear=false, disabled=false, width=170 }) {
    //const menuProps = {
    //    items: items,
    //    onClick: onclick
    //};

    return (
        <Select
            title={element}
            value={value}
            onChange={onclick}
            style={{
                width: width,
            }}
            allowClear={allowclear}
            options={items}
            disabled={disabled}
        />
        //<Dropdown menu={menuProps}>
        //    <Button value={value}>
        //        <Space>
        //            {element}
        //            <DownOutlined />
        //        </Space>
        //    </Button>
        //</Dropdown>
    );
}
import { DownOutlined } from "@ant-design/icons";
import { Button, Dropdown, Select, Space } from "antd";

export default function DropdownSelect({ element, value, items, onclick, allowclear }) {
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
                width: 110,
            }}
            allowClear={allowclear}
            options={items}
            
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
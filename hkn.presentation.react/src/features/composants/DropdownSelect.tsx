import { Select } from "antd";

export default function DropdownSelect({ element, value, items, onclick, allowclear=false, disabled=false, width=170 }) {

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
    );
}
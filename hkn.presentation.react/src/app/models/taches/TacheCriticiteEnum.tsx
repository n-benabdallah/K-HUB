import { WarningOutlined } from "@ant-design/icons";

export enum TacheCriticiteEnum {
    Normal = "Normal",
    Important = "Important",
    Critique = "Critique"
}

export const criticiteItems = [
    {
        label: 'Normal',
        value: 'Normal',
        key: 'Normal',
        color: 'transparent',
        icon: <WarningOutlined style={{ color: 'transparent' }} />,
    },
    {
        label: 'Important',
        value: 'Important',
        key: 'Important',
        color: 'orange',
        icon: <WarningOutlined style={{ color: 'orange' }} />,
    },
    {
        label: 'Critique',
        value: 'Critique',
        key: 'Critique',
        color: 'red',
        icon: <WarningOutlined style={{ color: 'red' }} />,
    },
];
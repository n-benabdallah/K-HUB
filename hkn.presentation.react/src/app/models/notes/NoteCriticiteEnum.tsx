import { WarningOutlined } from "@ant-design/icons";

export enum NoteCriticiteEnum {
    Normal = "Normal",
    Alerte = "Alerte",
    Important = "Important",
    Critique = "Critique"
}

// TODO affichage textuel de l'enum
// ex : "Specifique" => "Spécifique"
// définition de la couleur
// définition icone


export const noteCriticiteItems = [
    {
        label: 'Normal',
        value: 'Normal',
        key: 'Normal',
        color: 'transparent',
        icon: <WarningOutlined style={{ color: 'transparent' }} />,
    },
    {
        label: 'Alerte',
        value: 'Alerte',
        key: 'Alerte',
        color: 'gold',
        icon: <WarningOutlined style={{ color: 'gold' }} />,
    },
    {
        label: 'Important',
        value: 'Important',
        key: 'Important',
        color: 'orange',
        icon: <WarningOutlined style={ { color: 'orange' } } />,
    },
    {
        label: 'Critique',
        value: 'Critique',
        key: 'Critique',
        color: 'red',
        icon: <WarningOutlined style={ { color: 'red' } } />,
    },
];
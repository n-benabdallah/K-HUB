import { EyeOutlined } from "@ant-design/icons";

export enum NoteVisibiliteEnum {
    Manager = "Manager",
    Interne = "Interne",
    Assureur = "Assureur",
    Courtier = "Courtier",
    Client = "Client",
    General = "General"
}

export const noteVisibiliteItems = [
    {
        label: 'Manager',
        value: 'Manager',
        key: 'Manager',
        color: '#800020',
        icon: <EyeOutlined style={{ color: '#800020' }} />,
    },
    {
        label: 'Interne',
        value: 'Interne',
        key: 'Interne',
        color: '#DB7093',
        icon: <EyeOutlined style={ { color: '#DB7093' } } />,
    },
    {
        label: 'Assureur',
        value: 'Assureur',
        key: 'Assureur',
        color: '#002D62',
        icon: <EyeOutlined style={ { color: '#002D62' } } />,
    },
    {
        label: 'Courtier',
        value: 'Courtier',
        key: 'Courtier',
        color: '#0066b2',
        icon: <EyeOutlined style={ { color: '#0066b2' } } />,
    },
    {
        label: 'Client',
        value: 'Client',
        key: 'Client',
        color: '#5072A7',
        icon: <EyeOutlined style={ { color: "#5072A7" } } />,
    },
    {
        label: 'General',
        value: 'General',
        key: 'General',
        color: '#6CB4EE',
        icon: <EyeOutlined style={ { color: "#6CB4EE" } } />,
    },
];
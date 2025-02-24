import { CheckOutlined, ClockCircleOutlined, LockOutlined } from "@ant-design/icons"

export enum TacheStatutEnum {
    Brouillon = "Brouillon",
    Publie = "Publie",
    EnCours = "EnCours",
    EnAttente = "EnAttente",
    Termine = "Termine"
}

export const tacheStatutItems = [
    {
        label: 'Brouillon',
        value: 'Brouillon',
        key: 'Brouillon',
        logo: undefined
    },
    {
        label: 'Publie',
        value: 'Publie',
        key: 'Publie',
        logo: undefined
    },
    {
        label: 'En Cours',
        value: 'EnCours',
        key: 'EnCours',
        logo: <LockOutlined style={{ color: "red" }} />
    },
    {
        label: 'En Attente',
        value: 'EnAttente',
        key: 'EnAttente',
        logo: <ClockCircleOutlined style={{ color: "darkOrange" }} />
    },
    {
        label: 'Termine',
        value: 'Termine',
        key: 'Termine',
        logo: <CheckOutlined style={{ color: "green" }} />
    },
];
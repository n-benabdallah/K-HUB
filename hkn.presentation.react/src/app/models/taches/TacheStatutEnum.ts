export enum TacheStatutEnum {
	Brouillon = 0,
    Publie = 1,
    EnCours = 2,
    EnAttente = 3,
    Termine = 4
}

export const statutItems = [
    {
        label: 'Brouillon',
        value: 'Brouillon',
        key: 'Brouillon',
    },
    {
        label: 'Publie',
        value: 'Publie',
        key: 'Publie',
    },
    {
        label: 'En Cours',
        value: 'EnCours',
        key: 'EnCours',
    },
    {
        label: 'En Attente',
        value: 'EnAttente',
        key: 'EnAttente',
    },
    {
        label: 'Termine',
        value: 'Termine',
        key: 'Termine',
    },
];
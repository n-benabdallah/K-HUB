export enum TacheCategorieEnum {
    Production = "Production",
    Comptabilite = "Comptabilite",
    Gestion = "Gestion",
    Avenant = "Avenant",
    Courtier = "Courtier",
    Nominative = "Nominative",
    Sinistre = "Sinistre"
}

export const categorieItems = [
    {
        label: 'Production',
        value: 'Production',
        key: 'Production',
        color: 'gold',
        icon: <span style={{
            height: "15px",
            width: "15px",
            backgroundColor: 'gold',
            borderRadius: "50%",
            display: "inline-block"
        }}></span>
    },
    {
        label: 'Comptabilite',
        value: 'Comptabilite',
        key: 'Comptabilite',
        color: 'grey',
        icon: <span style={{
            height: "15px",
            width: "15px",
            backgroundColor: 'grey',
            borderRadius: "50%",
            display: "inline-block"
        }}></span>
    },
    {
        label: 'Gestion',
        value: 'Gestion',
        key: 'Gestion',
        color: 'blue',
        icon: <span style={{
            height: "15px",
            width: "15px",
            backgroundColor: 'blue',
            borderRadius: "50%",
            display: "inline-block"
        }}></span>
    },
    {
        label: 'Avenant',
        value: 'Avenant',
        key: 'Avenant',
        color: 'green',
        icon: <span style={{
            height: "15px",
            width: "15px",
            backgroundColor: 'green',
            borderRadius: "50%",
            display: "inline-block"
        }}></span>
    },
    {
        label: 'Courtier',
        value: 'Courtier',
        key: 'Courtier',
        color: 'purple',
        icon: <span style={{
            height: "15px",
            width: "15px",
            backgroundColor: 'purple',
            borderRadius: "50%",
            display: "inline-block"
        }}></span>
    },
    {
        label: 'Nominative',
        value: 'Nominative',
        key: 'Nominative',
        color: 'orange',
        icon: <span style={{
            height: "15px",
            width: "15px",
            backgroundColor: 'orange',
            borderRadius: "50%",
            display: "inline-block"
        }}></span>
    },
    {
        label: 'Sinistre',
        value: 'Sinistre',
        key: 'Sinistre',
        color: 'red',
        icon: <span style={{
            height: "15px",
            width: "15px",
            backgroundColor: 'red',
            borderRadius: "50%",
            display: "inline-block"
        }}></span>
    },
];
export enum EvenementEnum {
	Inscription = 0,
	Activation = 1,
	VerificationOrias = 2,
	Suspension = 3,
	Fermeture = 4,
	Reactivation = 5,
	Radiation = 6
}


type EvenementColorType = {
	Inscription: string,
	Activation: string,
	VerificationOrias: string,
	Suspension: string,
	Fermeture: string,
	Reactivation: string,
	Radiation: string
}

export const EvenementColor : EvenementColorType = {
	Inscription: "blue",
	Activation: "green",
	VerificationOrias: "blue",
	Suspension: "orange",
	Fermeture: "orange",
	Reactivation: "green",
	Radiation: "red"
}
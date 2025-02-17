export enum EvenementEnum {
	Inscription = "Inscription",
	Activation = "Activation",
	VerificationOrias = "VerificationOrias",
	Suspension = "Suspension",
	Fermeture = "Fermeture",
	Reactivation = "Reactivation",
	Radiation = "Radiation"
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
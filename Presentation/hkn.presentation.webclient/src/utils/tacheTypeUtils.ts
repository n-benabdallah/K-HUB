import { TacheType } from "../models/TacheType";

export function getTacheTypeTextColor(tacheType: TacheType) {
  switch (tacheType){
    case TacheType.AffaireNouvelle:
      return 'text-blue-700';
    case TacheType.Impaye:
      return 'text-red-700';
    default:
      throw new Error(`Not supported: ${tacheType}`);
  }
}

export function getTacheTypeText(tacheType: TacheType) {
  switch (tacheType){
    case TacheType.AffaireNouvelle:
      return 'Affaire nouvelle';
    case TacheType.Impaye:
      return 'Impayé';
    default:
      throw new Error('Not supported');
  }
}
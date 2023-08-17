import { TacheTypeEnum } from "../models/TacheTypeEnum";

export function getTacheTypeTextColor(tacheType: TacheTypeEnum) {
  switch (tacheType){
    case TacheTypeEnum.AffaireNouvelle:
      return 'text-blue-700';
    case TacheTypeEnum.Impayé:
      return 'text-red-700';
    default:
      throw new Error('Not supported');
  }
}

export function getTacheTypeText(tacheType: TacheTypeEnum) {
  switch (tacheType){
    case TacheTypeEnum.AffaireNouvelle:
      return 'Affaire nouvelle';
    case TacheTypeEnum.Impayé:
      return 'Impayé';
    default:
      throw new Error('Not supported');
  }
}
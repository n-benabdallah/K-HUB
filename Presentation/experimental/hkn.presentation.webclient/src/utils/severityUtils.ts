import { SeverityEnum } from "../models/SeverityEnum";

export function getSeverityBackgroundColor(severity: SeverityEnum) {
  switch (severity){
    case SeverityEnum.Critical:
      return 'bg-red-100';
    case SeverityEnum.Important:
      return 'bg-orange-100';
    case SeverityEnum.Warning:
      return 'bg-yellow-100';
    case SeverityEnum.Information:
      return 'bg-blue-100';
    default:
      throw new Error('Not supported');
  }
}

export function getSeverityTextColor(severity: SeverityEnum) {
  switch (severity){
    case SeverityEnum.Critical:
      return 'text-red-800';
    case SeverityEnum.Important:
      return 'text-orange-800';
    case SeverityEnum.Warning:
      return 'text-yellow-800';
    case SeverityEnum.Information:
      return 'text-blue-800';
    default:
      throw new Error('Not supported');
  }
}
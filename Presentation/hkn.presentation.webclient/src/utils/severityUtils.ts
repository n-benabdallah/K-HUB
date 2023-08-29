import { NoteCriticite } from "../models/NoteCriticite";
import { SeverityEnum } from "../models/SeverityEnum";

export function getSeverityBackgroundColor(severity: NoteCriticite) {
  switch (severity){
    case NoteCriticite.Critique:
      return 'bg-red-100';
    case NoteCriticite.Important:
      return 'bg-orange-100';
    case NoteCriticite.Alerte:
      return 'bg-yellow-100';
    case NoteCriticite.Information:
      return 'bg-blue-100';
    default:
      throw new Error('Not supported');
  }
}

export function getSeverityTextColor(severity: NoteCriticite) {
  switch (severity){
    case NoteCriticite.Critique:
      return 'text-red-800';
    case NoteCriticite.Important:
      return 'text-orange-800';
    case NoteCriticite.Alerte:
      return 'text-yellow-800';
    case NoteCriticite.Information:
      return 'text-blue-800';
    default:
      throw new Error('Not supported');
  }
}
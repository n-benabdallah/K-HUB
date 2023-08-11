import { AccessLevelEnum } from "../models/AccessLevelEnum";

export function getAccessLevelBackgroundColor(accessLevel: AccessLevelEnum) {
  switch (accessLevel){
    case AccessLevelEnum.Manager:
      return 'bg-red-100';
    case AccessLevelEnum.Interne:
      return 'bg-blue-100';
    case AccessLevelEnum.Courtier:
      return 'bg-teal-100';
    case AccessLevelEnum.Client:
      return 'bg-orange-100';
    case AccessLevelEnum.General:
      return 'bg-grey-100';
    case AccessLevelEnum.Assureur:
      return 'bg-purple-100';
    default:
      throw new Error('Not supported');
  }
}

export function getAccessLevelTextColor(accessLevel: AccessLevelEnum) {
  switch (accessLevel){
    case AccessLevelEnum.Manager:
      return 'text-red-800';
    case AccessLevelEnum.Interne:
      return 'text-blue-800';
    case AccessLevelEnum.Courtier:
      return 'text-teal-800';
    case AccessLevelEnum.Client:
      return 'text-orange-800';
    case AccessLevelEnum.General:
      return 'bg-grey-800';
    case AccessLevelEnum.Assureur:
      return 'bg-purple-800';
    default:
      throw new Error('Not supported');
  }
}

export function getAccessLevelText(accessLevel: AccessLevelEnum) {
  switch (accessLevel){
    case AccessLevelEnum.Manager:
      return 'Manager';
    case AccessLevelEnum.Interne:
      return 'Interne';
    case AccessLevelEnum.Courtier:
      return 'Courtier';
    case AccessLevelEnum.Client:
      return 'Client';
    case AccessLevelEnum.General:
      return 'Général';
    case AccessLevelEnum.Assureur:
      return 'Assureur';
    default:
      throw new Error('Not supported');
  }
}
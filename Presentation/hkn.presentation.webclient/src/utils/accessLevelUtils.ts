import { AccessLevelEnum } from "../models/AccessLevelEnum";
import { NoteVisibilite } from "../models/NoteVisibilite";

export function getAccessLevelBackgroundColor(accessLevel: NoteVisibilite) {
  switch (accessLevel){
    case NoteVisibilite.Manager:
      return 'bg-red-100';
    case NoteVisibilite.Interne:
      return 'bg-blue-100';
    case NoteVisibilite.Courtier:
      return 'bg-teal-100';
    case NoteVisibilite.Client:
      return 'bg-orange-100';
    case NoteVisibilite.General:
      return 'bg-grey-100';
    case NoteVisibilite.Assureur:
      return 'bg-purple-100';
    default:
      throw new Error('Not supported');
  }
}

export function getAccessLevelTextColor(accessLevel: NoteVisibilite) {
  switch (accessLevel){
    case NoteVisibilite.Manager:
      return 'text-red-800';
    case NoteVisibilite.Interne:
      return 'text-blue-800';
    case NoteVisibilite.Courtier:
      return 'text-teal-800';
    case NoteVisibilite.Client:
      return 'text-orange-800';
    case NoteVisibilite.General:
      return 'bg-grey-800';
    case NoteVisibilite.Assureur:
      return 'bg-purple-800';
    default:
      throw new Error('Not supported');
  }
}

export function getAccessLevelText(accessLevel: NoteVisibilite) {
  switch (accessLevel){
    case NoteVisibilite.Manager:
      return 'Manager';
    case NoteVisibilite.Interne:
      return 'Interne';
    case NoteVisibilite.Courtier:
      return 'Courtier';
    case NoteVisibilite.Client:
      return 'Client';
    case NoteVisibilite.General:
      return 'Général';
    case NoteVisibilite.Assureur:
      return 'Assureur';
    default:
      throw new Error('Not supported');
  }
}
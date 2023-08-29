import clsx from "clsx";
import Avatar from "../../controls/avatars/Avatar";
import Button from "../../controls/buttons/Button";
import UserIcon from "../../icons/UserIcon";
import { ITacheDTO } from "../../models/ITacheDTO"
import { getTacheTypeText, getTacheTypeTextColor } from "../../utils/tacheTypeUtils";
import { useTachesDispatch } from "../../contexts/TachesContext";
import TacheContextMenu from "./menus/TacheContextMenu";
import React from "react";
import { useMembres } from "../../contexts/MembresTacheContext";

interface IProps {
  tache: ITacheDTO;
  isReadOnly?: boolean;
  isActionable?: boolean;
  size?: 'sm' | 'lg';
}

export default function TacheOverview(props: IProps) {
  const membres = useMembres();
  const dispatch = useTachesDispatch();
  
  const [event, setEvent] = React.useState<React.MouseEvent<HTMLDivElement, MouseEvent> | undefined>(undefined);
  const overviewRef = React.useRef<HTMLDivElement>(null);

  //const isReadOnly = props.isReadOnly ?? false;
  const isActionable = props.isActionable ?? false;
  const size = props.size ?? 'lg';

  function openContextMenu(e: React.MouseEvent<HTMLDivElement, MouseEvent>) {
    e.preventDefault();
    setEvent(e);
  }

  function displayTitle() {
    if(size === 'sm')
      return (
        <button className='hover:underline focus:underline'
                onClick={() => dispatch({type: 'selected', tache: props.tache})}>
          {props.tache.titre}
        </button>
      )
    else
      return (
        <span>
          {props.tache.titre}
        </span>
      )
  }

  function displayAffectationUtilisateur() {
    if (size === 'sm') {
      return (
        <>
        {props.tache.affectationMembreId ?
          `${props.tache.affectationMembre.user.prenom} ${props.tache.affectationMembre.user.nom}`
          :
          'Non affecté'}
        </>
      )
    }

    return (
      <select value={props.tache.affectationMembreId ?? undefined} 
              onChange={(e) => dispatch({type: 'change_affectation', tache: props.tache, userId: e.target.value})} 
              className='border-0 text-sm'>
        <option value={undefined}>Non assigné</option>
        {membres.map(membre => {
          return (
            <option key={membre.id} value={membre.id}>{`${membre.user.prenom} ${membre.user.nom}`}</option>
          )
        })}
        {props.tache.titre}
      </select>
    )
  }

  return (
    <>
      <div ref={overviewRef} className={clsx('border-l-8 border-l-blue-700 rounded-tl p-2 flex flex-flow', { 'rounded-bl': size === 'sm' })} onContextMenu={openContextMenu}>
        <div className={clsx('flex flex-col', {'gap-1': size === 'sm'}, {'gap-4': size !== 'sm'})}>
          <span className={clsx('uppercase font-semibold', getTacheTypeTextColor(props.tache.type), {"text-sm": size === 'sm'})}>
            {getTacheTypeText(props.tache.type)}
          </span>
          <h1 className={clsx('text-2xl font-bold flex flex-row gap-4', { 'text-lg': size === 'sm' })}>
            <span className='text-gray-400'>#10</span>
            {displayTitle()}
          </h1>
          <div className={clsx('flex flex-row gap-2 items-center', { 'text-sm': size === 'sm' })}>
            <Avatar className={clsx('bg-gray-400 text-white', {'w-4 h-4': size === 'sm'}, {'w-6 h-6': size === 'lg'})}>
              <UserIcon className={clsx('-left-1', {'w-6 h-6': size === 'sm'}, {'w-8 h-8': size === 'lg'})} />
            </Avatar>
            {displayAffectationUtilisateur()}
          </div>
        </div>
        <div className='flex-1'>
          
        </div>
        {isActionable && 
          <div className='flex flex-col-reverse'>
            <div className='flex flex-row items-center'>
              <Button size='small' intent='primary'>Traité</Button>
              <Button size='small' intent='critical'>Promouvoir à urgent</Button>
            </div>
          </div>}
      </div>
      <TacheContextMenu
        tache={props.tache}
        callerRef={overviewRef} 
        event={event}
        />
    </>
  )
}
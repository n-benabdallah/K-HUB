import clsx from "clsx";
import React from "react"
import { useUsers } from "../../../contexts/UsersContext";
import { ITacheDTO } from "../../../models/ITacheDTO";
import { useTachesDispatch } from "../../../contexts/TachesContext";

interface IProps {
  callerRef: React.RefObject<HTMLDivElement>;
  event: React.MouseEvent<HTMLDivElement, MouseEvent> | undefined;
  tache: ITacheDTO;
}

export default function TacheContextMenu(props: IProps) {
  const [isVisible, setIsVisible] = React.useState<boolean>(false);
  const [positionX, setPositionX] = React.useState<number | undefined>(props.event?.clientX);
  const [positionY, setPositionY] = React.useState<number | undefined>(props.event?.clientY);
  const menuRef = React.useRef<HTMLDivElement>(null);
  const users = useUsers();
  const dispatch = useTachesDispatch();

  React.useEffect(() => {

    const offHandler = (event: Event) => {
      if(menuRef.current){
        setIsVisible(false);
      }
    }

    const offClickHandler = (event: MouseEvent) => {
      if(menuRef.current && !menuRef.current.contains(event.target as Node | null)){
        setIsVisible(false);
      }
    }

    const offContextMenuHandler = (event: MouseEvent) => {
      console.log(props.event);
      console.log(props.event?.currentTarget);
      if(menuRef.current && !props.callerRef?.current?.contains(event.target as Node | null)){
        setIsVisible(false);
      }
    }

    document.addEventListener('click', offClickHandler);
    document.addEventListener('contextmenu', offContextMenuHandler);
    document.addEventListener('drag', offHandler);
    return () => {
      document.removeEventListener('click', offClickHandler)
      document.removeEventListener('contextmenu', offContextMenuHandler)
      document.removeEventListener('drag', offHandler)
    }
  }, []);

  React.useEffect(() => {
    setPositionX(props.event?.clientX);
    setPositionY(props.event?.clientY);
  }, [props.event])

  React.useEffect(() => {
    if (props.event) setIsVisible(true);
    else setIsVisible(false);
  }, [props.event]);

  React.useLayoutEffect(() => {
    if (positionX && positionX + menuRef.current?.offsetWidth! > window.innerWidth) {
      setPositionX(positionX - menuRef.current?.offsetWidth!);
    }
  }, [positionX]);

  React.useLayoutEffect(() => {
    if (positionY && positionY + menuRef.current?.offsetHeight! > window.innerHeight) {
      setPositionY(positionY - menuRef.current?.offsetHeight!);
    }
  }, [positionY]);

  function onAffectation(userId: string | undefined) {
    dispatch({type: 'change_affectation', tache: props.tache, userId: userId});
    setIsVisible(false);
  }

  function onOverview() {
    dispatch({type: 'selected', tache: props.tache});
    setIsVisible(false);
  }

  const buttonStyle = 'px-3 py-1 w-full hover:bg-gray-400 focus:bg-gray-400 text-left hover:text-white focus:text-white'

  return (
    <div ref={menuRef}
      className={clsx('w-48 absolute z-10 rounded bg-gray-200', { 'hidden': !isVisible })}
      style={{ left: positionX, top: positionY }}>
        <div className='flex flex-col items-start'>
          <button className={buttonStyle} onClick={() => onOverview()}>Aperçu</button>
          <div className="inline-flex items-center justify-center w-full px-2">
              <hr className="w-full h-px my-3 bg-gray-900 border-0" />
              <span className="absolute px-3 font-medium text-gray-900 -translate-x-1/2 bg-gray-200 left-1/2 text-sm">Affecté à</span>
          </div>
          {users.filter(x => x.id !== props.tache.affectationUtilisateurId).map(user => {
            return <button key={user.id} 
                            className={buttonStyle}
                            onClick={() => onAffectation(user.id)}>
                      {`${user.prenom} ${user.nom}`}
                    </button>
          })}
          {props.tache.affectationUtilisateurId && 
          <button 
            className={buttonStyle}
            onClick={() => onAffectation(undefined)}>
              Désaffecter
          </button>}
        </div>
    </div>
  )
}
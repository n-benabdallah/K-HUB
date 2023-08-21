import React from "react";
import Tache from "../Tache";
import { useTaches, useTachesDispatch } from "../../../contexts/TachesContext";
import CloseIcon from "../../../icons/CloseIcon";

declare global {
  interface Window {
    tache_modal: HTMLDialogElement;
  }
}

export default function TacheModal() {
  const taches = useTaches();
  const dispatch = useTachesDispatch();

  React.useEffect(() => {
    if (taches.selected) window.tache_modal.showModal();
    else window.tache_modal.close();
  }, [taches.selected]);

  return (
    <>
      <dialog id='tache_modal' className='border shadow-lg rounded w-10/12 h-5/6'>
        <div className='flex flex-col gap-0'>
          <button className='right-0 px-2 py-1 absolute z-10 hover:bg-red-700 focus:bg-red-700 text-gray-800 hover:text-white focus:text-white'
                  onClick={() => dispatch({type: 'unselected'})}>
            <CloseIcon className="w-3 h-3" />
          </button>
          {taches.selected ?
            <Tache tache={taches.selected} isActionable />
          :null}
        </div>
      </dialog>
    </>
  )
}
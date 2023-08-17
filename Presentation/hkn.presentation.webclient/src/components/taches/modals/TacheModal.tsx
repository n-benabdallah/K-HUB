import React from "react";
import Tache from "../Tache";

declare global {
  interface Window {
    tache_modal: HTMLDialogElement;
  }
}

interface IProps {
  isOpen: boolean;
}

export default function TacheModal(props: IProps) {
  const [isOpen] = React.useState<boolean>(props.isOpen);

  React.useEffect(() => {
    if(isOpen) window.tache_modal.showModal();
    else window.tache_modal.close();
  }, [isOpen]);


  return (
    <>
      <dialog id='tache_modal' className='border shadow-lg rounded w-10/12 h-5/6'>
        <div className='flex flex-col gap-0'>
          <Tache isActionable />
        </div>
      </dialog>
    </>
  )
}
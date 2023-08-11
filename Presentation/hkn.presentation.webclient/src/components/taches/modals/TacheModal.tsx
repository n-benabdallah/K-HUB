import React from "react";
import Avatar from "../../../controls/avatars/Avatar";
import UserIcon from "../../../icons/UserIcon";
import LockIcon from "../../../icons/LockIcon";
import Tache from "../Tache";

export default function TacheModal() {
  const [isOpen, setIsOpen] = React.useState<boolean>(true);

  return (
    <>
      <dialog open={isOpen} className='border shadow-lg rounded w-10/12 h-5/6 flex flex-col gap-0'>
        <Tache />
      </dialog>
    </>
  )
}
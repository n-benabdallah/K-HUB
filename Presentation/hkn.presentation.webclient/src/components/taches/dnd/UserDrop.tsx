import { useDrop } from "react-dnd"
import clsx from "clsx";
import { TacheTypeEnum } from "../../../models/TacheTypeEnum";

export default function UserDrop() {
  const [{ canDrop, isOver }, drop] = useDrop(() => ({
    accept: TacheTypeEnum.AffaireNouvelle.toLocaleString(),
    drop: () => ({ name: 'Dustbin' }),
    collect: (monitor) => ({
      isOver: monitor.isOver(),
      canDrop: monitor.canDrop(),
    }),
  }))

  const isActive = canDrop && isOver;

  return (
    <>
      <div ref={drop} className={clsx('h-16', {'bg-green-400': canDrop}, {'bg-gray-400': !canDrop})}>
        Drozone
      </div>
    </>
  )
}
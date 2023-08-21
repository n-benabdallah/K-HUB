import clsx from "clsx";
import React from "react";
import { useDrop } from "react-dnd";

interface IProps {
  id?: string;
  title?: string;
  children: React.ReactNode;
  acceptTypes: string[];
}

export default function Column(props: IProps) {
  const [value, setValue] = React.useState<string>('na');

  const [{ canDrop, isOver }, drop] = useDrop(() => ({
    accept: props.acceptTypes,
    drop: () => {
      return { id: props.id }
    },
    collect: (monitor) => ({
      isOver: monitor.isOver(),
      canDrop: monitor.canDrop()
    }),
  }))

  const isActive = canDrop && isOver;

  return (
    <>
      <div className={clsx('border border-gray-300 w-72 max-w-full rounded', {'bg-green-100' : canDrop}, {'bg-green-300' : isActive})}>
        <div className={clsx('p-1 bg-gray-600 h-8 text-white', {'py-1 px-3': props.title})}>
          {props.title ??
            <select 
              value={value}
              onChange={(e) => setValue(e.target.value)}
              className='border-none focus:border-none text-sm p-1 bg-gray-600 text-white px-2 flex' 
              style={{appearance: 'none', outline: 'none'}}>
              <option value='all'>Tous</option>
              <option value='na'>Non affectés</option>
              <option value='other'>Autres</option>
            </select>
          }
        </div>
        <div className={clsx('p-2 flex flex-col gap-2 h-full')} ref={drop}>
          {props.children}
        </div>
      </div>
    </>
  )
}
import { useDrag } from 'react-dnd';

import { ITacheDTO } from "../../../models/ITacheDTO"
import { useSelectedTacheDispatch } from '../../../contexts/SelectedTacheContext';

interface IProps {
  tache: ITacheDTO;
}

interface DropResult {
  name: string
}

export default function TacheRow(props: IProps) {
  const dispatch = useSelectedTacheDispatch();

  const [{ isDragging }, drag] = useDrag(() => ({
    type: props.tache.type.toLocaleString(),
    end: (item, monitor) => {
      const dropResult = monitor.getDropResult<DropResult>()
      if (item && dropResult) {
        alert(`You dropped ${item} into ${dropResult.name}!`)
      }
    },
    collect: (monitor) => ({
      isDragging: monitor.isDragging(),
      handlerId: monitor.getHandlerId(),
    }),
  }))

  const opacity = isDragging ? 0.4 : 1

  return (
    <>
      <tr ref={drag} className="bg-white border-b dark:bg-gray-800 dark:border-gray-700 hover:bg-gray-50 dark:hover:bg-gray-600">
        <th scope="row" className="px-6 py-4 font-medium text-gray-900 whitespace-nowrap dark:text-white">
          {props.tache.id}
        </th>
        <td className="px-6 py-4">
          <button onClick={() => dispatch({type: 'selected', tache: props.tache})}>
            {props.tache.titre}
          </button>
        </td>
        <td className="px-6 py-4">
          {props.tache.description}
        </td>
        <td className="px-6 py-4">
          {props.tache.type}
        </td>
      </tr>
    </>
  )
}
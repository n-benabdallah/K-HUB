import { useDrag, } from "react-dnd"

interface DropResult {
  id?: string;
}

interface IProps {
  type: string;
  children: React.ReactNode;
  element: any;
  onDropped?: (element: unknown) => void;
}

export default function Element(props: IProps) {
  const [{ isDragging }, drag] = useDrag(() => ({
    type: props.type,
    end: (item, monitor) => {
      const dropResult = monitor.getDropResult<DropResult>()
      if (item && dropResult && dropResult.id && props.onDropped) {
        props.onDropped({id: dropResult.id, element: props.element});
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
      <div ref={drag} style={{opacity: opacity}}>
        {props.children}
      </div>
    </>
  )
}
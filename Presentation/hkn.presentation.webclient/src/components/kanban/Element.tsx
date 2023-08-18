import { useDrag, } from "react-dnd"
import DropResult from "./models/DropResult";

interface IProps {
  type: string;
  children: React.ReactNode;
  element: any;
  onDropped?: (id: string | undefined, item: unknown) => void;
}

export default function Element(props: IProps) {
  const [{ isDragging }, drag] = useDrag(() => ({
    type: props.type,
    end: (item, monitor) => {
      const dropResult = monitor.getDropResult<DropResult>()
      if (item && dropResult && props.onDropped) {
        props.onDropped(dropResult.id, props.element);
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
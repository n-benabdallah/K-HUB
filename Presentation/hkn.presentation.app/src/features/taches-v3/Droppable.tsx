import { useDroppable } from "@dnd-kit/core";
import { rectSortingStrategy, SortableContext } from "@dnd-kit/sortable";
import { LienTache } from "../../app/models/taches/LienTache";
import ReturnDiv from "../composants/ReturnDiv";
import ListItemTache from "./ListItemTache";


interface IMyProps {
    id: string,
    taches: LienTache[]
}

const Droppable = (props: IMyProps) => {
    const { setNodeRef } = useDroppable({ id });

    const droppableStyle = {
        padding: "20px 10px",
        border: "1px solid grey",
        borderRadius: "5px",
        width: "350px",
        overflowY: "scroll",
        overflowX: "hidden",
        height: props.id == "group1" ? "860px" : "400px"
    };

    return (
        <ReturnDiv
            content={
                <SortableContext id={props.id} items={props.taches} strategy={rectSortingStrategy}>
                    <div ref={setNodeRef} style={droppableStyle}>
                        {
                            props.taches.map((tache: LienTache) => (
                                <ListItemTache key={tache.id} idTache={tache.id} isDeleted={tache.estSupprime} />
                            ))}
                    </div>
                </SortableContext>
            }
        />
    );
};

export default Droppable;

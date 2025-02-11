import { useDroppable } from "@dnd-kit/core";
import { rectSortingStrategy, SortableContext } from "@dnd-kit/sortable";
import { LienTache } from "../../app/models/taches/LienTache";
import ReturnDiv from "../composants/ReturnDiv";
import ListItemTache from "./ListItemTache";


//interface IMyProps {
//    id: string,
//    taches: LienTache[]
//}

const Droppable = ({ id, taches }) => {
    const { setNodeRef } = useDroppable({ id });

    const droppableStyle = {
        padding: "2% 1%",
        border: "1px solid grey",
        borderRadius: "5px",
        minWidth: "350px",
        overflowY: "scroll",
        overflowX: "hidden",
        minHheight: id == "group1" ? "860px" : "400px"
    };

    return (
        <ReturnDiv
            content={
                <SortableContext id={id} items={taches} strategy={rectSortingStrategy}>
                    <div ref={setNodeRef} style={droppableStyle}>
                        {
                            taches.map((tache: LienTache) => (
                                <ListItemTache key={tache.id} idTache={tache.id} isDeleted={tache.estSupprime} />
                            ))}
                    </div>
                </SortableContext>
            }
        />
    );
};

export default Droppable;

import { useDroppable } from "@dnd-kit/core";
import { rectSortingStrategy, SortableContext } from "@dnd-kit/sortable";
import { LienTache } from "../../app/models/taches/LienTache";
import ListItemTache from "./ListItemTache";
import { Button, Tooltip } from "antd";
import { PlusOutlined } from "@ant-design/icons";
import CreerTache from "./CreerTache";
import { useState } from "react";


const Droppable = ({ id, taches, majRender, categorieItems, categorieColors, criticiteItems, typeItems }) => {
    const { setNodeRef } = useDroppable({ id });
    const [addTache, setAddTache] = useState(false);

    const droppableStyle = {
        padding: "20px 10px",
        border: "1px solid grey",
        borderRadius: "5px",
        width: "350px",
        overflowY: "scroll",
        overflowX: "hidden",
        height: id == "group1" ? "860px" : "400px"
    };

    return (
        <SortableContext id={id} items={taches} strategy={rectSortingStrategy}>
            <div ref={setNodeRef} style={droppableStyle}>
                {id == "group1" ?
                    <>
                        <Tooltip title="Ajouter">
                            <Button onClick={() => setAddTache(!addTache)} style={{ color: "green", borderColor: "green", display: "block", margin: "auto", marginBottom: "10px" }} shape="circle" icon={<PlusOutlined />} />
                        </Tooltip>
                        {addTache ?
                            <CreerTache functionMaj={() => { majRender(); setAddTache(false); }} categorieItems={categorieItems} categorieColors={categorieColors} typeItems={typeItems} criticiteItems={criticiteItems} />
                            : <></>
                        }                        
                    </>
                    : 
                    <></>
                }
                {
                    taches.map((tache: LienTache) => (
                        <ListItemTache key={tache.id} idTache={tache.id} isDeleted={tache.estSupprime} />
                ))}
            </div>
        </SortableContext>
    );
};

export default Droppable;

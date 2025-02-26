import { DndContext, KeyboardSensor, PointerSensor, useSensor, useSensors } from "@dnd-kit/core";
import { arrayMove as dndKitArrayMove, sortableKeyboardCoordinates } from "@dnd-kit/sortable";
import { Flex, message, Space } from "antd";
import { useEffect, useState } from "react";
import Droppable from "./Droppable";
import { LienTache } from "../../../services/models/taches/LienTache";
import { Tache, ModifierTacheCommand } from "../../../services/models/taches/Tache";
import { TacheStatutEnum } from "../../../services/models/taches/TacheStatutEnum";
import { useStore } from "../../../services/stores/Store";
import ReturnDiv from "../../commun/ReturnDiv";

//type Items = {
//    group1: LienTache[] | undefined,
//    group2: LienTache[] | undefined,
//    group3: LienTache[] | undefined,
//    group4: LienTache[] | undefined,
//    group5: LienTache[] | undefined,
//    group6: LienTache[] | undefined,
//    group7: LienTache[] | undefined
//}

function AffecterTaches() {
    const { tacheStore } = useStore();
    const { listerTachesFeature, modifierTacheFeature } = tacheStore;

    const [items, setItems] = useState({
            group1: [],
            group2: [],
            group3: [],
            group4: [],
            group5: [],
            group6: [],
            group7: [],
        });        

    const itemsPersonne = {
        group1: undefined,
        group2: ["3fa85f64-5717-4562-b3fc-2c963f66afa6", "Jaques"],
        group3: ["01eea2bd-89f8-4d7b-92cd-1fce8ddd7208", "Daniel"],
        group4: ["5169e99e-28a5-4d37-c5f0-08dc91d72b61", "Harry"],
        group5: ["562c1772-06aa-4121-b8cb-692fb72f7229", "Cover"],
        group6: ["076193ee-adc0-4c1d-8f85-2e9ac8c5a047", "Jean"],
        group7: ["0beafe91-5fa7-4883-b9b2-3db519260eba", "Peuplu"]
    };

    useEffect(() => {
        listerTachesFeature(false)
            .then(() => {
                console.log(tacheStore.liensTaches);
                setItems({
                    group1: tacheStore.liensTaches?.filter(lienTache => lienTache.tache.statut?.toString() != TacheStatutEnum.Brouillon && lienTache.tache.personneAffecteeId == itemsPersonne["group1"]),
                    group2: tacheStore.liensTaches?.filter(lienTache => lienTache.tache.statut?.toString() != TacheStatutEnum.Brouillon && lienTache.tache.personneAffecteeId == itemsPersonne["group2"][0]),
                    group3: tacheStore.liensTaches?.filter(lienTache => lienTache.tache.statut?.toString() != TacheStatutEnum.Brouillon && lienTache.tache.personneAffecteeId == itemsPersonne["group3"][0]),
                    group4: tacheStore.liensTaches?.filter(lienTache => lienTache.tache.statut?.toString() != TacheStatutEnum.Brouillon && lienTache.tache.personneAffecteeId == itemsPersonne["group4"][0]),
                    group5: tacheStore.liensTaches?.filter(lienTache => lienTache.tache.statut?.toString() != TacheStatutEnum.Brouillon && lienTache.tache.personneAffecteeId == itemsPersonne["group5"][0]),
                    group6: tacheStore.liensTaches?.filter(lienTache => lienTache.tache.statut?.toString() != TacheStatutEnum.Brouillon && lienTache.tache.personneAffecteeId == itemsPersonne["group6"][0]),
                    group7: tacheStore.liensTaches?.filter(lienTache => lienTache.tache.statut?.toString() != TacheStatutEnum.Brouillon && lienTache.tache.personneAffecteeId == itemsPersonne["group7"][0]),
                });
            })
    }, [listerTachesFeature])


    const handleAffectation = (tache: Tache, personneAffectee: string | undefined) => {
        const updatedTache = new Tache(tache);
        updatedTache.personneAffecteeId = personneAffectee;

        if (personneAffectee == undefined) {
            updatedTache.affectationDate = undefined;
        }

        const command = new ModifierTacheCommand();
        command.tache = updatedTache;
        modifierTacheFeature(command)
            .then(() => {
                message.info(personneAffectee + '  a été affectée à la tâche ' + tache.titre);
            });
    };

    const sensors = useSensors(
        useSensor(PointerSensor),
        useSensor(KeyboardSensor, {
            coordinateGetter: sortableKeyboardCoordinates
        })
    );

    const removeAtIndex = (array : [], index: number) => {
        return [...array.slice(0, index), ...array.slice(index + 1)];
    };

    const insertAtIndex = (array: [], index: number, item: LienTache) => {
        return [...array.slice(0, index), item, ...array.slice(index)];
    };

    const arrayMove = (array: [], oldIndex: number, newIndex: number) => {
        return dndKitArrayMove(array, oldIndex, newIndex);
    };

    const handleDragOver = ({ over, active }) => {
        const overId = over?.id;

        if (!overId) {
            return;
        }

        const activeContainer = active.data.current.sortable.containerId;
        const overContainer = over.data.current?.sortable.containerId;

        if (!overContainer) {
            return;
        }

        if (activeContainer !== overContainer) {
            setItems((items) => {
                const activeIndex = active.data.current.sortable.index;
                const overIndex = over.data.current?.sortable.index || 0;

                return moveBetweenContainers(
                    items,
                    activeContainer,
                    activeIndex,
                    overContainer,
                    overIndex,
                    items[activeContainer][activeIndex]//active.id
                );
            });
        }
    };

    const handleDragEnd = ({ active, over }) => {
        console.log(items);
        if (!over) {
            return;
        }

        if (active.id !== over.id) {
            const activeContainer = active.data.current.sortable.containerId;
            const overContainer = over.data.current?.sortable.containerId || over.id;
            const activeIndex = active.data.current.sortable.index;
            const overIndex = over.data.current?.sortable.index || 0;

            setItems((items) => {
                let newItems;
                if (activeContainer === overContainer) {
                    newItems = {
                        ...items,
                        [overContainer]: arrayMove(
                            items[overContainer],
                            activeIndex,
                            overIndex
                        )
                    };
                } else {
                    newItems = moveBetweenContainers(
                        items,
                        activeContainer,
                        activeIndex,
                        overContainer,
                        overIndex,
                        items[activeContainer][activeIndex]//active.id
                    );
                }

                return newItems;
            });
        }
    };

    const moveBetweenContainers = (
        items,
        activeContainer: string | number,
        activeIndex: number,
        overContainer: string,
        overIndex: number,
        item: LienTache
    ) => {
        if (overContainer == "group1") 
            handleAffectation(item.tache, undefined);
        else
            handleAffectation(item.tache, itemsPersonne[overContainer][0]);
        return {
            ...items,
            [activeContainer]: removeAtIndex(items[activeContainer], activeIndex),
            [overContainer]: insertAtIndex(items[overContainer], overIndex, item)
        };
    };

    return (
        <ReturnDiv
            content={
                <DndContext
                    sensors={sensors}
                    onDragEnd={handleDragEnd}
                    onDragOver={handleDragOver}
                >
                    <Space>
                        <Droppable id={"group1"} taches={items["group1"]} key={"group1"} />
                        <Flex style={{ display: "flex", }}>
                            <Space wrap>
                                {Object.keys(items).map((group) => (
                                    group != "group1" ?
                                        <Space wrap direction="vertical">
                                            <span>{itemsPersonne[group][1]} :</span>
                                            <Droppable id={group} taches={items[group]} />
                                        </Space>
                                        : <></>
                                ))}
                            </Space>
                        </Flex>
                    </Space>
                </DndContext>
            }
        />
    );
}

export default AffecterTaches;

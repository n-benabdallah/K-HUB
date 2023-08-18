import React from "react";
import { useTaches, useTachesDispatch } from "../../../contexts/TachesContext";
import axios from "axios";
import { ITacheDTO } from "../../../models/ITacheDTO";
import { API_URL } from "../../../environment";
import { mutate } from "swr";

interface IProps {
  children: React.ReactNode;
}

export default function TacheWrapper(props: IProps) {
  const { changeAffectationQueue } = useTaches();
  const dispatch = useTachesDispatch();

  React.useEffect(() => {
    console.log(changeAffectationQueue);
    changeAffectationQueue.forEach((tache) => {
      changeAffectation(tache);
    })
  }, [changeAffectationQueue]);

  async function changeAffectation(tache: ITacheDTO) {
    const userId = tache.affectationUtilisateurId || null;
    await axios.put(`${API_URL}/api/taches/${tache.id}/affectee/${userId}`);
    handleAfterChange(tache);
  }

  function handleAfterChange(tache: ITacheDTO) {
    mutate('/taches');
    dispatch({type: 'dequeue_change_affectation', tache});
  }

  return (
    <>
      {props.children}
    </>
  )
}
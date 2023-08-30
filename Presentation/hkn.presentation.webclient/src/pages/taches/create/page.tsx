import { useOidcAccessToken } from "@axa-fr/react-oidc";
import axios from "axios";
import { useForm } from "react-hook-form";
import { ITacheDTO } from "../../../models/ITacheDTO";
import { API_URL } from "../../../environment";
import { TacheStatut } from "../../../models/TacheStatut";
import { TacheType } from "../../../models/TacheType";
import { TacheVisibilite } from "../../../models/TacheVisibilite";
import { TacheCriticite } from "../../../models/TacheCriticite";

interface Inputs {
  titre: string;
  text: string;
}

export default function Page() {
  const { accessToken } = useOidcAccessToken();
  const {
    register,
    handleSubmit,
  } = useForm<Inputs>({reValidateMode: 'onChange'});

  async function onSubmit(data: Inputs) {
    try {
      await axios.post<ITacheDTO>(`${API_URL}/api/v1.0-dev/taches`, {
        relatedType: "projet",
        statut: TacheStatut.Publie,
        type: TacheType.AffaireNouvelle,
        visibilite: TacheVisibilite.Interne,
        criticite: TacheCriticite.Information,
        titre: data.titre,
        description: data.text,
        related: "00000000-0000-0000-0000-000000000000",
      } as ITacheDTO, { headers: { Authorization: accessToken }});
    } catch (err) {

    }
  }

  return (
    <>
      <form onSubmit={handleSubmit(onSubmit)} className='flex flex-col gap-4'>
        <input type='text' {...register('titre', { required: true })} />
        <textarea {...register('text')} />
        <button type='submit'>Créer</button>
      </form>
    </>
  )
}
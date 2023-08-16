import { useOidcAccessToken } from "@axa-fr/react-oidc";
import axios from "axios";
import { useForm } from "react-hook-form";
import { ITacheDTO } from "../../../models/ITacheDTO";
import { API_URL } from "../../../environment";
import { StatusEnum } from "../../../models/StatusEnum";
import { SeverityEnum } from "../../../models/SeverityEnum";
import { TacheTypeEnum } from "../../../models/TacheTypeEnum";
import { AccessLevelEnum } from "../../../models/AccessLevelEnum";

interface Inputs {
  titre: string;
  text: string;
}

export default function Page() {
  const { accessToken } = useOidcAccessToken();
  const {
    register,
    handleSubmit,
    watch,
    formState: { errors, isValid },
  } = useForm<Inputs>({reValidateMode: 'onChange'});

  async function onSubmit(data: Inputs) {
    try {
      const note = await axios.post<ITacheDTO>(`${API_URL}/api/taches`, {
        statut: StatusEnum.Published,
        severity: SeverityEnum.Important,
        type: TacheTypeEnum.AffaireNouvelle,
        accessLevel: AccessLevelEnum.Courtier,
        titre: data.titre,
        description: data.text,
        related: "00000000-0000-0000-0000-000000000000",
        createdById: "00000000-0000-0000-0000-000000000000"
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
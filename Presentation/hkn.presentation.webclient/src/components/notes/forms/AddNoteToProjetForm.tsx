import { useForm, SubmitHandler } from "react-hook-form";
import { useSWRConfig } from "swr";
import axios from 'axios';
import { INoteDTO } from "../../../models/INoteDTO";
import { API_URL } from "../../../environment";
import { AccessLevelEnum } from "../../../models/AccessLevelEnum";
import React from "react";
import { useOidcAccessToken, useOidcUser } from "@axa-fr/react-oidc";
import { TacheTypeEnum } from "../../../models/TacheTypeEnum";

interface IProps {
  projetId: string;
  disabled: boolean;
}

interface Inputs {
  text: string;
}

export default function AddNoteToProjetForm(props: IProps) {
  const { accessToken } = useOidcAccessToken();
  const { mutate, cache } = useSWRConfig();
  const {
    register,
    handleSubmit,
    watch,
    formState: { errors, isValid },
  } = useForm<Inputs>({reValidateMode: 'onChange'});

  async function onSubmit(data: Inputs) {
    try {
      const note = await axios.post<INoteDTO>(`${API_URL}/api/notes`, {
        text: data.text,
        category: 'Person',
        accessLevel: AccessLevelEnum.Courtier,
        related: props.projetId,
        createdById:"00000000-0000-0000-0000-000000000000"
      } as INoteDTO, { headers: { Authorization: accessToken }});
      mutate(`/projets/${props.projetId}/notes`)
    } catch (err) {

    }
  }

  return (
    <>
      <form onSubmit={handleSubmit(onSubmit)}>
        <div className="w-full mb-4 border border-gray-200 rounded-lg bg-gray-50 dark:bg-gray-700 dark:border-gray-600">
          <div className="flex items-center justify-between px-3 py-2 border-b dark:border-gray-600">
            <div className="flex flex-wrap items-center divide-gray-200 sm:divide-x dark:divide-gray-600">
              <div className="flex items-center space-x-1 sm:pr-4">
                <button disabled={props.disabled} type="button" className="p-2 text-gray-500 rounded cursor-pointer hover:text-gray-900 hover:bg-gray-100 dark:text-gray-400 dark:hover:text-white dark:hover:bg-gray-600">
                  <svg className="w-4 h-4" aria-hidden="true" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 12 20">
                    <path stroke="currentColor" strokeLinejoin="round" strokeWidth="2" d="M1 6v8a5 5 0 1 0 10 0V4.5a3.5 3.5 0 1 0-7 0V13a2 2 0 0 0 4 0V6" />
                  </svg>
                  <span className="sr-only">Attach file</span>
                </button>
              </div>
              <div className="flex flex-wrap items-center space-x-1 sm:pl-4">
                <button disabled={props.disabled} type="button" className="p-2 text-gray-500 rounded cursor-pointer hover:text-gray-900 hover:bg-gray-100 dark:text-gray-400 dark:hover:text-white dark:hover:bg-gray-600">
                  <svg className="w-4 h-4" aria-hidden="true" xmlns="http://www.w3.org/2000/svg" fill="currentColor" viewBox="0 0 20 20">
                    <path d="M18 7.5h-.423l-.452-1.09.3-.3a1.5 1.5 0 0 0 0-2.121L16.01 2.575a1.5 1.5 0 0 0-2.121 0l-.3.3-1.089-.452V2A1.5 1.5 0 0 0 11 .5H9A1.5 1.5 0 0 0 7.5 2v.423l-1.09.452-.3-.3a1.5 1.5 0 0 0-2.121 0L2.576 3.99a1.5 1.5 0 0 0 0 2.121l.3.3L2.423 7.5H2A1.5 1.5 0 0 0 .5 9v2A1.5 1.5 0 0 0 2 12.5h.423l.452 1.09-.3.3a1.5 1.5 0 0 0 0 2.121l1.415 1.413a1.5 1.5 0 0 0 2.121 0l.3-.3 1.09.452V18A1.5 1.5 0 0 0 9 19.5h2a1.5 1.5 0 0 0 1.5-1.5v-.423l1.09-.452.3.3a1.5 1.5 0 0 0 2.121 0l1.415-1.414a1.5 1.5 0 0 0 0-2.121l-.3-.3.452-1.09H18a1.5 1.5 0 0 0 1.5-1.5V9A1.5 1.5 0 0 0 18 7.5Zm-8 6a3.5 3.5 0 1 1 0-7 3.5 3.5 0 0 1 0 7Z" />
                  </svg>
                  <span className="sr-only">Settings</span>
                </button>
              </div>
            </div>
          </div>
          <div className="px-4 py-2 bg-white rounded-b-lg dark:bg-gray-800">
            <label htmlFor="editor" className="sr-only">Publish post</label>
            <textarea disabled={props.disabled} id="editor" {...register('text', { required: true, minLength: 2 })} rows={8} className="block w-full px-0 text-sm text-gray-800 bg-white border-0 dark:bg-gray-800 focus:ring-0 dark:text-white dark:placeholder-gray-400" placeholder="&Eacute;crire une note..." required></textarea>
          </div>
        </div>
        <button type="submit" disabled={!isValid || props.disabled} className="w-full px-5 py-2.5 text-sm font-medium text-center text-white bg-blue-700 rounded-lg focus:ring-4 focus:ring-blue-200 dark:focus:ring-blue-900 hover:bg-blue-800 disabled:bg-blue-900 disabled:focus:bg-blue-900 disabled:hover:bg-blue-900">
          Publier
        </button>
      </form>
    </>
  )
}
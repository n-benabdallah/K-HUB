import useSWR from 'swr';

import { IDocumentDTO } from "../../../models/IDocumentDTO";
import { API_URL } from '../../../environment';
import { useForm } from 'react-hook-form';

interface IFormProps {
  file: Blob[];
}

export default function Page() {
  const { register, handleSubmit } = useForm<IFormProps>();
  const { data, error, mutate } = useSWR<IDocumentDTO[]>('/documents', { refreshInterval: 5 });

  const onSubmit = async (data: IFormProps) => {
    const formData = new FormData();
    formData.append("file", data.file[0]);

    const res = await fetch(`${API_URL}/api/v1.0-dev/documents`, {
      method: "POST",
      body: formData,
    }).then((res) => res.json());
    mutate();
  };

  return (
    <>
      <div className='flex flex-col gap-2'>
        <div>
          <ul>
            {data?.map(document => {
              return (
                <li key={document.id}>
                  <a href={`${API_URL}/api/v1.0/documents/${document.id}/securiser`}>
                    {document.name}
                  </a>
                </li>
              )
            })}
          </ul>
        </div>
        <form onSubmit={handleSubmit(onSubmit)} className='flex flex-col gap-2'>
          <p>Uploader un document</p>
          <input type='file' {...register('file', { required: true })} />
          <button type='submit'>Upload</button>
        </form>
      </div>
    </>
  )
}
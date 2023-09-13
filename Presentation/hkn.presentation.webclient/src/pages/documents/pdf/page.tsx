import useSWR from 'swr';

import { IDocumentDTO } from "../../../models/IDocumentDTO";
import { API_URL } from '../../../environment';

export default function Page() {
  const { data, error } = useSWR<IDocumentDTO[]>('/documents', {refreshInterval : 0});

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
        <p>Uploader un document</p>
        <input type='file' />
      </div>
    </>
  )
}
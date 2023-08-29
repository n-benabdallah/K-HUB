import { useState, useEffect } from 'react';
import { IAdresseDTO } from '../../models/IAdresseDTO';
import { useDebounce } from 'use-debounce';
import { useClickAway } from "@uidotdev/usehooks";
import { API_URL } from '../../environment';
import clsx from 'clsx';

function getDisplayLine(adresse: IAdresseDTO): string {
  return `${adresse.numero} ${adresse.rue}, ${adresse.codePostal} ${adresse.ville} (${adresse.codeVille})`;
}

export interface IProps extends React.HTMLAttributes<HTMLInputElement> {
}

export default function AutoComplete(props: IProps) {
  const [error, setError] = useState<string | undefined>(undefined);
  const [search, setSearch] = useState<string>('');
  const [areSearchResultsDisplayed, setAreSearchResultsDisplayed] = useState<boolean>(false);
  const [result, setResult] = useState<IAdresseDTO | undefined>(undefined);
  const [searchResults, setSearchResults] = useState<IAdresseDTO[]>([]);

  const [debouncedText] = useDebounce(search, 1000, { maxWait: 2000 });
  console.log(error);

  const ref = useClickAway<HTMLDivElement>(() => {
    setAreSearchResultsDisplayed(false);
  });

  useEffect(() => {
    const abortController = new AbortController();
    if (debouncedText.length > 3 && debouncedText.length < 200
      && (!result || getDisplayLine(result) !== search)) {
      setAreSearchResultsDisplayed(true);
      getAdresses(debouncedText, abortController)
        .then((results) => {
          setSearchResults(results);
        });
    }
    return () => {
      abortController.abort();
    }
  }, [debouncedText]);

  function onResultClick(adresse: IAdresseDTO) {
    setSearch(getDisplayLine(adresse));
    setResult(adresse);
    setAreSearchResultsDisplayed(false);
  }

  async function getAdresses(text: string, abortController: AbortController): Promise<IAdresseDTO[]> {
    var result = await fetch(`${API_URL}/api/v1.0-dev/adresses?query=${text}`, { signal: abortController.signal });
    if (!result.ok) {
      setError("Une erreur est survenue.");
      return [];
    } else {
      setError(undefined);
      return await result.json();
    }
  }

  return (
    <>
      <div className='flex flex-col gap-2'>
        <input type='text' value={search} onChange={(event) => setSearch(event.target.value)} placeholder='Recherche ...' {...props} />
        <div ref={ref} className={clsx('relative', { 'hidden': !areSearchResultsDisplayed })}>
          <div className='absolute z-30 bg-white border rounded w-full flex flex-col gap-1'>
            {searchResults.map(adresse => {
              return (
                <div onClick={() => onResultClick(adresse)} className='p-1 hover:bg-gray-300 cursor-pointer'>
                  {getDisplayLine(adresse)}
                </div>
              )
            })}
          </div>
        </div>
      </div>
    </>
  )
}
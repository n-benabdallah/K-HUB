import useSWR from 'swr';

import Avatar from "../../controls/avatars/Avatar";
import Button from "../../controls/buttons/Button";
import LockIcon from "../../icons/LockIcon";
import UserIcon from "../../icons/UserIcon";
import { INoteDTO } from '../../models/INoteDTO';
import NotesList from '../notes/lists/NotesList';
import ProjetCard from '../projets/cards/ProjetCard';
import ProcedureCard from '../procedures/cards/ProcedureCard';
import TacheOverview from './TacheOverview';
import { ITacheDTO } from '../../models/ITacheDTO';
import { TacheTypeEnum } from '../../models/TacheTypeEnum';

interface IProps {
  isReadOnly?: boolean;
  isActionable?: boolean;
}

export default function Tache(props: IProps) {
  const { data: dataNotes, error: errorNotes } = useSWR<INoteDTO[]>(`/projets/17b10dee-16e4-4aa9-64d1-08db8f4c5554/notes`);

  const isReadOnly = props.isReadOnly ?? false;
  const isActionable = props.isActionable ?? false;
  return (
    <>
      <TacheOverview tache={{titre: 'My Task', id: '10', type: TacheTypeEnum.AffaireNouvelle, createdBy: { prenom: 'Rasit', nom: 'Sen' }} as ITacheDTO} />
      <div className='bg-gray-100 p-2 flex flex-row'>
        <div className='grid grid-cols-2 gap-2'>
          <div className='flex flex-row gap-2 items-center'>
            <LockIcon className='w-4 h-4' />
            <Avatar className='bg-gray-400 w-4 h-4 text-white'>
              <UserIcon className='w-6 h-6 -left-1' />
            </Avatar>
          </div>
          <div>Les charpentiers du dimanche</div>
          <div>Hoken courtage</div>
          <div>RCD-220028793</div>
        </div>
      </div>
      <div className='p-2 overflow-y-auto grid grid-cols-12 gap-4'>
        <div className='col-span-7 flex flex-col gap-2'>
          <div className='flex flex-col gap-2'>
            <h2 className='text-xl font-semibold'>Description</h2>
            <p>
              Lorem ipsum dolor sit amet, consectetur adipiscing elit. Donec ut eleifend dolor, sed auctor libero. Donec et dignissim leo. Nunc ullamcorper elit justo. Aenean hendrerit sagittis dui id porttitor. Aenean ornare tincidunt euismod. Sed commodo augue convallis congue ultrices. Proin tristique fringilla arcu eget hendrerit. Fusce posuere vitae risus at cursus. Suspendisse potenti. In at sagittis ipsum. Aliquam ut dui tortor. Aliquam ac magna purus. Ut pharetra arcu ante, sollicitudin lacinia magna vehicula at. Maecenas eu purus tristique, porta tortor vitae, porta augue.
            </p>
          </div>
          <div className='flex flex-col gap-2'>
            <h2 className='text-xl font-semibold'>Notes</h2>
            <div className='pl-4'>
              {dataNotes ? 
                <NotesList notes={dataNotes} />
              : null}
            </div>
          </div>
        </div>
        <div className='col-span-3 flex flex-col gap-4'>
          <div className='flex flex-col gap-1'>
            <h2 className='text-xl font-semibold'>ISOLPRO</h2>
            <ProjetCard />
          </div>
          <h2 className='text-xl font-semibold'>Courtier</h2>
        </div>
        <div className='col-span-2 flex flex-col gap-4'>
          <div className='flex flex-col gap-1'>
            <h2 className='text-xl font-semibold'>Actions</h2>
            <Button size='small'>Relancer dossier incomplet</Button>
            <Button size='small'>Rejeter</Button>
          </div>
          <div className='flex flex-col gap-1'>
            <h2 className='text-xl font-semibold'>Procédures</h2>
            <ProcedureCard />
          </div>
        </div>
      </div>
    </>
  )
}
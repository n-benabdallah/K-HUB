import { useState } from "react";
import clsx from "clsx";
import Badge from "../controls/badges/Badge";
import NotesList from "../components/notes/lists/NotesList";
import { INoteDTO } from "../models/INoteDTO";
import Button from "../controls/buttons/Button";

interface IProps {
  notes: INoteDTO[];
}

export default function Tache(props: IProps) {
  const [openTab, setOpenTab] = useState<number>(0);

  return (
    <>
      <div className='flex flex-col gap-4'>
        <div className='flex flex-col gap-8'>
          <h1 className='text-4xl font-extrabold tracking-tight text-gray-900 flex flex-col items-start gap-1'>
            <Badge className='text-2xl uppercase font-bold'>
              Affaire nouvelle
            </Badge>
            Pablo construction
          </h1>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <ul className="w-full divide-y divide-gray-200 dark:divide-gray-700">
                <li className="pb-3 sm:pb-4">
                  <div className="flex items-center space-x-4">
                    <div className="flex-1 min-w-0">
                      <p className="text-sm font-medium text-gray-900 truncate dark:text-white">
                        Date création
                      </p>
                    </div>
                    <div className="inline-flex items-center text-base font-semibold text-gray-900 dark:text-white">
                      26/06/23 15:11
                    </div>
                  </div>
                </li>
                <li className="py-3 sm:py-4">
                  <div className="flex items-center space-x-4">
                    <div className="flex-1 min-w-0">
                      <p className="text-sm font-medium text-gray-900 truncate dark:text-white">
                        Datte affectation
                      </p>
                      <p className="text-sm text-gray-500 truncate dark:text-gray-400">
                        2 mois d'attente de traitement
                      </p>
                    </div>
                    <div className="inline-flex items-center text-base font-semibold text-gray-900 dark:text-white">
                      26/08/23 15:11
                    </div>
                  </div>
                </li>
              </ul>
            </div>
            <div>
              <Button>Verouiller</Button>
              <Button intent='critical'>Promouvoir en urgent</Button>
            </div>
          </div>
          <hr className="w-48 h-1 mx-auto my-4 bg-gray-100 border-0 rounded md:my-10 dark:bg-gray-700"></hr>
          <NotesList notes={props.notes} />
          <hr className="w-48 h-1 mx-auto my-4 bg-gray-100 border-0 rounded md:my-10 dark:bg-gray-700"></hr>
        </div>
        <h2 className='text-3xl text-center'>Les procédures</h2>
        <div className="w-full bg-white border border-gray-200 rounded-lg shadow">
          <ul className="flex flex-wrap text-sm font-medium text-center text-gray-500 border-b border-gray-200 rounded-t-lg bg-gray-50" id="defaultTab" data-tabs-toggle="#defaultTabContent" role="tablist">
            <li className="mr-2">
              <button type="button" role="tab"
                aria-controls="about"
                aria-selected="true"
                className={clsx('inline-block p-4 rounded-tl-lg hover:bg-gray-100', { 'text-blue-600': openTab === 0 })}
                onClick={() => setOpenTab(0)}>
                Relance simple
              </button>
            </li>
            <li className="mr-2">
              <button type="button" role="tab"
                aria-controls="about"
                aria-selected="true"
                className={clsx('inline-block p-4 rounded-tl-lg hover:bg-gray-100', { 'text-blue-600': openTab === 1 })}
                onClick={() => setOpenTab(1)}>
                Relance et résiliation
              </button>
            </li>
            <li className="mr-2">
              <button type="button" role="tab"
                aria-controls="about"
                aria-selected="true"
                className={clsx('inline-block p-4 rounded-tl-lg hover:bg-gray-100', { 'text-blue-600': openTab === 2 })}
                onClick={() => setOpenTab(2)}>
                Autres
              </button>
            </li>
          </ul>
          <div>
            <div className={clsx('p-4 bg-white rounded-lg md:p-8', { 'hidden': openTab !== 0 })} id="about" role="tabpanel" aria-labelledby="about-tab">
              <h2 className="mb-3 text-3xl font-extrabold tracking-tight text-gray-900 dark:text-white">Powering innovation & trust at 200,000+ companies worldwide</h2>
              <p className="mb-3 text-gray-500 dark:text-gray-400">Empower Developers, IT Ops, and business teams to collaborate at high velocity. Respond to changes and deliver great customer and employee service experiences fast.</p>
              <a href="#" className="inline-flex items-center font-medium text-blue-600 hover:text-blue-800 dark:text-blue-500 dark:hover:text-blue-700">
                Learn more
                <svg className="w-2.5 h-2.5 ml-2" aria-hidden="true" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 6 10">
                  <path stroke="currentColor" stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="m1 9 4-4-4-4" />
                </svg>
              </a>
            </div>
            <div className={clsx('p-4 bg-white rounded-lg md:p-8', { 'hidden': openTab !== 1 })} id="services" role="tabpanel" aria-labelledby="services-tab">
              <h2 className="mb-5 text-2xl font-extrabold tracking-tight text-gray-900 dark:text-white">We invest in the world’s potential</h2>
              <ul role="list" className="space-y-4 text-gray-500 dark:text-gray-400">
                <li className="flex space-x-2 items-center">
                  <svg className="flex-shrink-0 w-3.5 h-3.5 text-blue-600 dark:text-blue-500" aria-hidden="true" xmlns="http://www.w3.org/2000/svg" fill="currentColor" viewBox="0 0 20 20">
                    <path d="M10 .5a9.5 9.5 0 1 0 9.5 9.5A9.51 9.51 0 0 0 10 .5Zm3.707 8.207-4 4a1 1 0 0 1-1.414 0l-2-2a1 1 0 0 1 1.414-1.414L9 10.586l3.293-3.293a1 1 0 0 1 1.414 1.414Z" />
                  </svg>
                  <span className="leading-tight">Dynamic reports and dashboards</span>
                </li>
                <li className="flex space-x-2 items-center">
                  <svg className="flex-shrink-0 w-3.5 h-3.5 text-blue-600 dark:text-blue-500" aria-hidden="true" xmlns="http://www.w3.org/2000/svg" fill="currentColor" viewBox="0 0 20 20">
                    <path d="M10 .5a9.5 9.5 0 1 0 9.5 9.5A9.51 9.51 0 0 0 10 .5Zm3.707 8.207-4 4a1 1 0 0 1-1.414 0l-2-2a1 1 0 0 1 1.414-1.414L9 10.586l3.293-3.293a1 1 0 0 1 1.414 1.414Z" />
                  </svg>
                  <span className="leading-tight">Templates for everyone</span>
                </li>
                <li className="flex space-x-2 items-center">
                  <svg className="flex-shrink-0 w-3.5 h-3.5 text-blue-600 dark:text-blue-500" aria-hidden="true" xmlns="http://www.w3.org/2000/svg" fill="currentColor" viewBox="0 0 20 20">
                    <path d="M10 .5a9.5 9.5 0 1 0 9.5 9.5A9.51 9.51 0 0 0 10 .5Zm3.707 8.207-4 4a1 1 0 0 1-1.414 0l-2-2a1 1 0 0 1 1.414-1.414L9 10.586l3.293-3.293a1 1 0 0 1 1.414 1.414Z" />
                  </svg>
                  <span className="leading-tight">Development workflow</span>
                </li>
                <li className="flex space-x-2 items-center">
                  <svg className="flex-shrink-0 w-3.5 h-3.5 text-blue-600 dark:text-blue-500" aria-hidden="true" xmlns="http://www.w3.org/2000/svg" fill="currentColor" viewBox="0 0 20 20">
                    <path d="M10 .5a9.5 9.5 0 1 0 9.5 9.5A9.51 9.51 0 0 0 10 .5Zm3.707 8.207-4 4a1 1 0 0 1-1.414 0l-2-2a1 1 0 0 1 1.414-1.414L9 10.586l3.293-3.293a1 1 0 0 1 1.414 1.414Z" />
                  </svg>
                  <span className="leading-tight">Limitless business automation</span>
                </li>
              </ul>
            </div>
            <div className={clsx('p-4 bg-white rounded-lg md:p-8', { 'hidden': openTab !== 2 })} id="statistics" role="tabpanel" aria-labelledby="statistics-tab">
              <dl className="grid max-w-screen-xl grid-cols-2 gap-8 p-4 mx-auto text-gray-900 sm:grid-cols-3 xl:grid-cols-6 dark:text-white sm:p-8">
                <div className="flex flex-col">
                  <dt className="mb-2 text-3xl font-extrabold">73M+</dt>
                  <dd className="text-gray-500 dark:text-gray-400">Developers</dd>
                </div>
                <div className="flex flex-col">
                  <dt className="mb-2 text-3xl font-extrabold">100M+</dt>
                  <dd className="text-gray-500 dark:text-gray-400">Public repositories</dd>
                </div>
                <div className="flex flex-col">
                  <dt className="mb-2 text-3xl font-extrabold">1000s</dt>
                  <dd className="text-gray-500 dark:text-gray-400">Open source projects</dd>
                </div>
              </dl>
            </div>
          </div>
        </div>
      </div>
    </>
  )
}
import { useNetworkState, useBattery } from '@uidotdev/usehooks';

export default function MainFooter() {
  const network = useNetworkState();
  const battery = useBattery();
  return (
    <>
      <footer className="bg-white rounded-lg m-4">
        <div className="w-full max-w-screen-xl mx-auto p-4 md:py-8">
          <div className="sm:flex sm:items-center sm:justify-between">
            <a href="https://flowbite.com/" className="flex items-center mb-4 sm:mb-0">
              <img src="/logos/hoken-logo.png" className="h-3 mr-3" alt="Hoken Logo" />
            </a>
            <ul className="flex flex-wrap items-center mb-6 text-sm font-medium text-gray-500 sm:mb-0 dark:text-gray-400">
              <li>
                <a href="#" className="mr-4 hover:underline md:mr-6 ">A propos</a>
              </li>
              <li>
                <a href="#" className="mr-4 hover:underline md:mr-6">Conditions d'utilisations</a>
              </li>
              <li>
                <a href="#" className="hover:underline">Contact</a>
              </li>
            </ul>
          </div>
          <hr className="my-6 border-gray-200 sm:mx-auto lg:my-8" />
          <span className="block text-sm text-gray-500 sm:text-center">
            © {new Date().getFullYear()} <a href="https://hoken.fr/" className="hover:underline">Hoken</a>. Tous droits reservés.
          </span>
          <span className='block text-sm text-gray-500 sm:text-center'>{`${network.online ? 'L\'utilisateur est connecté' : 'L\'utilisateur est déconnecté'}`}</span>
          {battery.supported && 
            <span className='block text-sm text-gray-500 sm:text-center'>{`${battery.level && battery.level *100}% - ${battery.charging ? 'En charge' : 'Batterie'}`}</span>
          }
        </div>
      </footer>
    </>
  )
}
import { useOidc, useOidcUser } from "@axa-fr/react-oidc";
import { Link } from "react-router-dom";

export default function TopNavbar() {
  const { logout, login, isAuthenticated } = useOidc();
  const { oidcUser } = useOidcUser();

  return (
    <>
      <nav className="bg-white border-gray-200 dark:bg-gray-900">
        <div className="max-w-screen-xl flex flex-wrap items-center justify-between mx-auto p-4">
          <Link to="/" className="flex items-center">
            <img src="/logos/hoken-logo.png" className="h-6 mr-3" alt="Hoken Logo" />
          </Link>
          <div className="flex items-center md:order-2">
            {isAuthenticated ?
              <>
                <b className='pr-2'>{oidcUser?.given_name} {oidcUser?.family_name}</b>({oidcUser?.email})
                <button 
                  type="button"
                  className='ml-4 px-3 py-2 text-xs font-medium text-center inline-flex items-center text-white bg-blue-700 rounded-lg hover:bg-blue-800 focus:ring-4 focus:outline-none focus:ring-blue-300 ' 
                  onClick={() => logout('http://localhost:3000')}>
                    Logout
                </button>
              </>
            :
            <button 
              type="button"
              className='ml-4 px-3 py-2 text-xs font-medium text-center inline-flex items-center text-white bg-blue-700 rounded-lg hover:bg-blue-800 focus:ring-4 focus:outline-none focus:ring-blue-300 ' 
              onClick={() => login('http://localhost:3000/projets')}>
                Login
            </button>
            }
          </div>
          <div className="items-center justify-between hidden w-full md:flex md:w-auto md:order-1" id="navbar-user">
            <ul className="flex flex-col font-medium p-4 md:p-0 mt-4 border border-gray-100 rounded-lg bg-gray-50 md:flex-row md:space-x-8 md:mt-0 md:border-0 md:bg-white">
              <li>
                <Link to='/projets' 
                   className="block py-2 text-gray-900 rounded hover:bg-gray-100 md:hover:bg-transparent md:hover:text-blue-700 md:p-0 ">
                    Projets
                </Link>
              </li>
              <li>
                <Link to='/taches' 
                  className="block py-2 text-gray-900 rounded hover:bg-gray-100 md:hover:bg-transparent md:hover:text-blue-700 md:p-0 ">
                  Tâches
                </Link>
              </li>
              <li>
                <Link to='/taches/affectation' 
                  className="block py-2 text-gray-900 rounded hover:bg-gray-100 md:hover:bg-transparent md:hover:text-blue-700 md:p-0 ">
                  Affectation
                </Link>
              </li>
              <li>
                <Link to='/adresses' 
                  className="block py-2 text-gray-900 rounded hover:bg-gray-100 md:hover:bg-transparent md:hover:text-blue-700 md:p-0 ">
                  Adresses
                </Link>
              </li>
              <li>
                <Link to='/documents' 
                  className="block py-2 text-gray-900 rounded hover:bg-gray-100 md:hover:bg-transparent md:hover:text-blue-700 md:p-0 ">
                  Documents
                </Link>
              </li>
            </ul>
          </div>
        </div>
      </nav>

    </>
  )
}
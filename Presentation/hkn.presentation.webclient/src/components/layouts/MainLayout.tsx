import { Outlet } from 'react-router-dom';
import { Provider as ProjectSignalRProvider } from '../../contexts/ProjetSignalRContext';

import TopNavbar from "./navbars/TopNavbar";
import { SWRConfig } from 'swr';
import axios from 'axios';
import { API_URL } from '../../environment';
import { useOidc, useOidcAccessToken, useOidcUser } from '@axa-fr/react-oidc';

export default function MainLayout() {
	const { isAuthenticated } = useOidc();
	const { oidcUser } = useOidcUser();
	const { accessToken } = useOidcAccessToken();

	return (
		<>
			<SWRConfig value={{
						refreshInterval: 10000,
						fetcher: async (path) => {
							const result = await axios.get(`${API_URL}/api${path}`, { headers: { Authorization: accessToken }});
							return result.data;
						}
					}}>
						<ProjectSignalRProvider connectEnabled={oidcUser !== undefined}
                  url={`${API_URL}/hubs/projet`}
                  accessTokenFactory={() => accessToken}
                  dependencies={[accessToken]}
                  automaticReconnect
                  >
							<TopNavbar />
							<main id='top-navigation-menu' className='p-4'>
								<Outlet />
							</main>
				</ProjectSignalRProvider>
			</SWRConfig>
		</>
	)
}
import { Outlet } from 'react-router-dom';
import { Provider as ProjectSignalRProvider } from '../../contexts/ProjetSignalRContext';

import TopNavbar from "./navbars/TopNavbar";
import { SWRConfig } from 'swr';
import axios from 'axios';
import { API_URL } from '../../environment';
import { useOidcAccessToken, useOidcUser } from '@axa-fr/react-oidc';
import MainFooter from './footers/MainFooter';

export default function MainLayout() {
	const { oidcUser } = useOidcUser();
	const { accessToken } = useOidcAccessToken();

	return (
		<>
			<SWRConfig value={{
						refreshInterval: 10000,
						fetcher: async (path: string, abortController: AbortController | undefined) => {
							const result = await axios.get(`${API_URL}/api/v1.0-beta${path}`, { signal: abortController?.signal, headers: { Authorization: accessToken }});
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
							<main id='top-navigation-menu' className='flex flex-col items-center p-4'>
								<div className='max-w-6xl w-full'>
									<Outlet />
								</div>
							</main>
							<MainFooter />
				</ProjectSignalRProvider>
			</SWRConfig>
		</>
	)
}
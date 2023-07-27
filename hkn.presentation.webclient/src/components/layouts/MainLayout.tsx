import { Outlet } from 'react-router-dom';
import { useNavigate } from "react-router-dom";

import TopNavbar from "./navbars/TopNavbar";
import React from 'react';
import { AuthenticationContext } from '../../contexts/AuthenticationContext';

export default function MainLayout() {
	const navigate = useNavigate();
	const { email } = React.useContext(AuthenticationContext);

	React.useEffect(() => {
		if(!email) {
			navigate('/authentification/login')
		}
	}, [email])

	return (
		<>
			<TopNavbar />
			<main className='p-4'>
				<Outlet />
			</main>
		</>
	)
}
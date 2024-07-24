import {Container} from 'semantic-ui-react';
import { observer } from 'mobx-react-lite';
import { Outlet, ScrollRestoration, useLocation } from 'react-router-dom';
import { ToastContainer } from 'react-toastify';
import Home from '../../features/home/Home';

function App() {
  const location = useLocation();

  return (
    <>
    <ScrollRestoration/>
          <ToastContainer position='bottom-right' hideProgressBar theme='colored' />
          {location.pathname === '/' ? <Home /> : (
        <>
          <Container style={{marginTop: '7em'}}>
            <Outlet/>
          </Container>
        </>  
      )}
    </>
  )
}

export default observer(App);

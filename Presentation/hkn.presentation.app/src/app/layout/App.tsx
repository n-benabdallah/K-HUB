import { Outlet } from 'react-router-dom';
import { Container } from 'semantic-ui-react';

import React, { useState } from 'react';

import type { MenuProps } from 'antd';
import { Breadcrumb, Layout, Menu, theme } from 'antd';
import Notes from '../../features/notes/Notes';

const { Content, Footer, Sider } = Layout;

type MenuItem = Required<MenuProps>['items'][number];

function getItem(
    label: React.ReactNode,
    key: React.Key,
    icon?: React.ReactNode,
    children?: MenuItem[],
): MenuItem {
    return {
        key,
        icon,
        children,
        label,
    } as MenuItem;
}

const items: MenuItem[] = [
    //getItem('Option 1', '1',),
    //getItem('Option 2', '2',),
    getItem('Notes', 'Notes', '', [
        getItem('Lister', 'Lister'),
        getItem('Filtrer', 'Filtrer'),
        getItem('Ajouter', 'Ajouter'),
    ]),
    getItem('Taches', 'sub2', '', [getItem('Team 1', '6'), getItem('Team 2', '8')]),
    //getItem('Files', '9',),
];


const App: React.FC = () => {
    const [collapsed, setCollapsed] = useState(false);
    const [selectedItem, setSelectedItem] = useState('3');
    const {
        token: { colorBgContainer, borderRadiusLG },
    } = theme.useToken();

    return (
        <Layout style={{ minHeight: '100vh' }}>
            <Sider collapsible collapsed={collapsed} onCollapse={(value) => setCollapsed(value)}>
                <div className="demo-logo-vertical" />
                <Menu theme="dark" defaultSelectedKeys={[selectedItem]} mode="inline" items={items} onSelect={(e) => { setSelectedItem(e.key) }} />
            </Sider>
            <Layout>
                {/*<Header >Welcome to Reactivities</Header>*/}
                <Content style={{ margin: '0 16px' }}>
                    <Breadcrumb style={{ margin: '16px 0' }}>
                        <Breadcrumb.Item>User</Breadcrumb.Item>
                        <Breadcrumb.Item>Admin</Breadcrumb.Item>
                    </Breadcrumb>
                    <div
                        style={{
                            padding: 24,
                            minHeight: 360,
                            background: colorBgContainer,
                            borderRadius: borderRadiusLG,
                        }}
                    >
                        {location.pathname === '/' ?
                            <Notes selectedOption={selectedItem} />
                            :
                            <>
                                <Container style={{ marginTop: '7em' }}>
                                    <Outlet />
                                </Container>
                            </>
                         }
                    </div>
                </Content>
                <Footer style={{ textAlign: 'center' }}>
                </Footer>
            </Layout>
        </Layout>
    );
};

export default App;
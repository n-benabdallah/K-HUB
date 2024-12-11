import { Container } from 'semantic-ui-react';

import React, { useState } from 'react';

import type { MenuProps } from 'antd';
import { Breadcrumb, Layout, Menu, theme } from 'antd';
import ListerAgences2 from '../../features/courtiers-v2/ListerAgences';
import ListerAgences3 from '../../features/courtiers-v3/ListerAgences';
import Notes from '../../features/notes/Notes';
import AffecterTaches from '../../features/taches/AffecterTaches';
import Taches from '../../features/taches/Taches';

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
    getItem('Courtiers-v2', 'ListerAgences2',),
    getItem('Courtiers-v3', 'ListerAgences3',),
    getItem('Notes', 'Notes', '', [
        getItem('Ajouter', 'AjouterNotes'),
    ]),
    getItem('Taches', 'Taches', '', [
        getItem('Affecter', 'AffecterTaches'),
        getItem('Ajouter', 'CreerTache')
    ]),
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
                <Menu theme="dark" defaultSelectedKeys={[selectedItem]} mode="inline" items={items} onSelect={(e) => { setSelectedItem(e.key); console.log(selectedItem) }} />
            </Sider>
            <Layout>
                {/*<Header >Welcome to Reactivities</Header>*/}
                <Content style={{ margin: '0 16px'}}>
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
                            zIndex: "0",
                            position: "relative"
                        }}
                    >
                        {/*location.pathname === '/' ||*/ selectedItem == "AjouterNotes" ?
                            <Notes />
                            : selectedItem == "AffecterTaches" ?
                                <AffecterTaches />
                                : selectedItem == "CreerTache" ?
                                    <Taches />
                                    : selectedItem == "ListerAgences2" ?
                                        <ListerAgences2 />
                                    : selectedItem == "ListerAgences3" ?
                                        <ListerAgences3 />
                                    :
                                    <>
                                        <Container style={{ marginTop: '7em' }}>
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
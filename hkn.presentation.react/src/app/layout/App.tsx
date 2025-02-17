import React, { useState } from 'react';

import type { MenuProps } from 'antd';
import { Breadcrumb, Button, Flex, Layout, Menu, Popconfirm, theme } from 'antd';
import Notes from '../../features/notes/Notes';
import AffecterTaches from '../../features/taches/AffecterTaches';
import Taches from '../../features/taches/Taches';
import ListerAgences from '../../features/courtiers/ListerAgences';
import ConfigProvider from './ConfigProvider';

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
    getItem('Courtiers', 'ListerAgences',),
    getItem('Notes', 'Notes', '', [
        getItem('Ajouter', 'AjouterNotes'),
    ]),
    getItem('Taches', 'Taches', '', [
        getItem('Affecter', 'AffecterTaches'),
        getItem('Ajouter', 'CreerTache')
    ]),
];


const App: React.FC = () => {
    const [collapsed, setCollapsed] = useState(false);
    const [selectedItem, setSelectedItem] = useState('3');
    const {
        token: { colorBgContainer, borderRadiusLG },
    } = theme.useToken();

    return (
        <ConfigProvider content={
            <Layout style={{ minHeight: '100vh' }}>

                <Sider collapsible collapsed={collapsed} onCollapse={(value) => setCollapsed(value)}>
                    <div className="demo-logo-vertical" />
                    <Menu theme="dark" defaultSelectedKeys={[selectedItem]} mode="inline" items={items} onSelect={(e) => { setSelectedItem(e.key); console.log(selectedItem) }} />
                </Sider>
                <Layout>
                    {/*<Header >Welcome to Reactivities</Header>*/}
                    <Content style={{ margin: '0 1%' }}>
                        <Breadcrumb style={{ margin: '1% 0' }}>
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
                                <Notes coucheMetierId={''} coucheMetier={''} />
                                : selectedItem == "AffecterTaches" ?
                                    <AffecterTaches />
                                    : selectedItem == "CreerTache" ?
                                        <Taches coucheMetierId={''} coucheMetier={''} />
                                        : selectedItem == "ListerAgences" ?
                                            <ListerAgences />
                                            :
                                            <>
                                                <Flex style={{ marginTop: '7em' }}>
                                                </Flex>
                                            </>
                            }
                        </div>
                    </Content>
                    <Footer style={{ textAlign: 'center' }}>
                    </Footer>
                </Layout>
            </Layout>
        }/>
    );
};

export default App;
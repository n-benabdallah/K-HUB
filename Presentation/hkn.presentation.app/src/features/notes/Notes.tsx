/* eslint-disable react-refresh/only-export-components */
import { Col, Row, Space } from 'antd';
import { observer } from 'mobx-react-lite';
import { useEffect, useState } from 'react';
import { LienNote } from '../../app/models/notes/LienNote';
import { useStore } from '../../app/stores/Store';
import CreerNote from './CreerNote';
import NoteFiche from './NoteFiche';
import NotesFilter from './NotesFilter';
import AfficherNote from './AfficherNote';

interface IMyProps { selectedOption: string, }

export default observer(function NotesList(props: IMyProps) {    
    const { noteStore } = useStore();
    const { listAllNotes } = noteStore;
    const [localLiensNotes, setLocalLiensNotes] = useState(noteStore.liensNotes);
    const [localSelectedOption, setLocalSelectedOption] = useState(props.selectedOption);
    const [columns, setColumns] = useState([]);

    if (props.selectedOption != localSelectedOption) {
        listAllNotes(false)
            .then(() => {
                setLocalLiensNotes(noteStore.liensNotes);
                majRender(noteStore.liensNotes!);
            })
        setLocalSelectedOption(props.selectedOption);
    }

    function majRender(liens: LienNote[]) {
        const cols = [];
        for (let i = 0; i < liens.length; i++) {
            cols.push(
                <Col key={i.toString()} span={6}>
                    {/*<NoteFiche idNote={liens[i].id} isDeleted={liens[i].estSupprime} />*/}
                    <AfficherNote idNote={liens[i].id} isDeleted={liens[i].estSupprime} functionMaj={majRender} />
                </Col>,
            );
        }
        setColumns(cols);
    }

    useEffect(() => {
        listAllNotes(false)
            .then(() => {
                console.log(noteStore.liensNotes);
                setLocalLiensNotes(noteStore.liensNotes);
                majRender(noteStore.liensNotes!);
            })
        setLocalSelectedOption(props.selectedOption);
    }, [listAllNotes])

   
    return (
        <>
            <Space
                direction="vertical"
                size="middle"
                style={{
                    display: 'flex',
                }}
            >
                <CreerNote functionMaj={majRender} />
                <NotesFilter functionMaj={majRender} />
                {columns}
            </Space>
        </>
    );
});
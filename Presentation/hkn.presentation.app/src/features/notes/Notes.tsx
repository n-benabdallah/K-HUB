/* eslint-disable react-refresh/only-export-components */
import { Col, Row } from 'antd';
import { observer } from 'mobx-react-lite';
import { useEffect, useState } from 'react';
import { useStore } from '../../app/stores/Store';
import NoteFiche from './NoteFiche';
import NoteCreate from './NoteCreate';
import { LienNote } from '../../app/models/notes/LienNote';

const gutters: Record<PropertyKey, number> = {};
const vgutters: Record<PropertyKey, number> = {};
const colCounts: Record<PropertyKey, number> = {};

[8, 16, 24, 32, 40, 48].forEach((value, i) => {
    gutters[i] = value;
});
[8, 16, 24, 32, 40, 48].forEach((value, i) => {
    vgutters[i] = value;
});
[2, 3, 4, 6, 8, 12].forEach((value, i) => {
    colCounts[i] = value;
});

//const Notes: React.FC = () => {
export default observer(function NotesList() {
    const [gutterKey, setGutterKey] = useState(1);
    const [vgutterKey, setVgutterKey] = useState(1);
    const [colCountKey, setColCountKey] = useState(2);

    //const cols = [];
    //const colCount = colCounts[colCountKey];
    const cols = [];
    for (let i = 0; i < 0; i++) {
        cols.push(
            <Col key={i.toString()} span={6}>
                <div>test</div>
            </Col>,
        );
    }


    const { noteStore } = useStore();
    const { listAllNotes, deleteNote, restoreNote, publishNote } = noteStore;
    const [localLiensNotes, setLocalLiensNotes] = useState(noteStore.liensNotes);
    const [columns, setColumns] = useState(cols);

    function majRender(liens: LienNote[]) {
        const cols = [];
        for (let i = 0; i < liens.length; i++) {
            cols.push(
                <Col key={i.toString()} span={6}>
                    <NoteFiche idNote={liens[i].id} isDeleted={liens[i].estSupprime} />
                </Col>,
            );
        }
        setColumns(cols);
    }

    useEffect(() => {
        listAllNotes(true)
            .then(() => {
                console.log(noteStore.liensNotes);
                setLocalLiensNotes(noteStore.liensNotes);
                majRender(noteStore.liensNotes!);
                //const cols = [];
                //for (let i = 0; i < noteStore.liensNotes.length; i++) {
                //    cols.push(
                //        <Col key={i.toString()} span={6}>
                //            <NoteFiche idNote={noteStore.liensNotes[i].id} />
                //        </Col>,
                //    );
                //}
                //setColumns(cols);
                
            })

    }, [listAllNotes])

   
    return (
        <>
            <Row gutter={[gutters[gutterKey], vgutters[vgutterKey]]}>
                <NoteCreate functionMaj={majRender} />
            </Row>
       
            <Row gutter={[gutters[gutterKey], vgutters[vgutterKey]]}>
                {columns}
            </Row>
        </>
    );
});

//export default Notes;
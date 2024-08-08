import { DeleteOutlined } from '@ant-design/icons';
import { Button, Progress } from 'antd';
import { useState } from 'react';
import { useTimer } from 'react-timer-hook';

export default function MyTimer({ timer, whileWaiting, onClick }) {
    const {
        totalSeconds,
        seconds,
        minutes,
        hours,
        days,
        isRunning,
        start,
        pause,
        resume,
        restart,
    } = useTimer({ expiryTimestamp: new Date(), autoStart: false, onExpire: () => { onClick(); setToDelete(false); } });

    const [toDelete, setToDelete] = useState(false)
    const initial = timer;

    return (
        <Button id="btn" danger shape="circle" onClick={() => {
            if (toDelete) {
                setToDelete(false);
                whileWaiting(false);
                pause();
            }
            else
            {
                setToDelete(true);
                whileWaiting(true);
                const time = new Date();
                time.setSeconds(time.getSeconds() + initial);

                restart(time);
            }
            
        }}>
            {toDelete ?
                <Progress type="circle" percent={(totalSeconds * 100 / initial)} size={30} status="exception" />
                :
                <DeleteOutlined />
            }
            
        </Button>

        //<div style= {{ textAlign: 'center' }}>
        //    <h1>react - timer - hook </h1>
        //    < p > Timer Demo </p>
        //    < div style = {{ fontSize: '100px' }}>
        //        <span>{ days } </span>:<span>{hours}</span >: <span>{ minutes } </span>:<span>{seconds}</span>
        //        <Progress type="circle" percent = { totalSeconds } size = { 20} status = "exception" />
        //    </div>
        //    <p> { isRunning? 'Running': 'Not running' } </p>
        //    <button onClick = { start } > Start </button>
        //    <button onClick = { pause } > Pause </button>
        //    <button onClick = { resume } > Resume </button>
        //    <button onClick = {() => {
        //        // Restarts to 5 minutes timer
        //        const time = new Date();
        //        time.setSeconds(time.getSeconds() + 300);
        //        restart(time)
        //    }}> Restart </button>
        //</div>
    );
}
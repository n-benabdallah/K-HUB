import { DeleteOutlined } from '@ant-design/icons';
import { Progress } from 'antd';
import { useState } from 'react';
import { useTimer } from 'react-timer-hook';
import BoutonDanger from './BoutonDanger';
import { BoutonShapeEnum, BoutonSizeEnum } from './BoutonEnum';

export default function BoutonTimer({ timer, whileWaiting, disabled, onClick }) {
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
        <BoutonDanger
            shape={BoutonShapeEnum.circle}
            size={BoutonSizeEnum.default}
            disabled={disabled}
            onClick={() => {
                if (toDelete) {
                    setToDelete(false);
                    whileWaiting(false);
                    pause();
                }
                else {
                    setToDelete(true);
                    whileWaiting(true);
                    const time = new Date();
                    time.setSeconds(time.getSeconds() + initial);

                    restart(time);
                }
            } }
            content={toDelete ?
                <Progress type="circle" percent={(totalSeconds * 100 / initial)} size={30} status="exception" />
                :
                <DeleteOutlined />}
        />  
    );
}
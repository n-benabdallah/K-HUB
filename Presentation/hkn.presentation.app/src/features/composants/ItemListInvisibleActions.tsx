import { List } from "antd";
import { useState } from "react";

export default function ItemListInvisibleActions({ key, avatar, titre, description, style = { display: "flex", justifyContent: "space-between" }, action, copiable=true }) {
    const [hover, setHover] = useState(false);
    return (
        <List.Item key={key} onMouseEnter={() => setHover(true)} onMouseLeave={() => setHover(false)}>
            <List.Item.Meta
                avatar={avatar}
                title={titre/*<Flex>{titre} {copiable && hover ? <div style={{cursor:"pointer"}} onClick={() => navigator.clipboard.writeText(titre)}><CopyOutlined /> </div> : undefined} </Flex>*/}
                description={description}
                style={style}
            />
            {hover ? action : undefined}   
        </List.Item>
        
    );
}
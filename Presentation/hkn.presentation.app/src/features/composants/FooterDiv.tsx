export default function FooterDiv({ content, footer, distance }) {

    return (
        <>
            {content}
            <div style={{ position: "absolute", bottom: distance }}>{footer}</div>
        </>

    );
}
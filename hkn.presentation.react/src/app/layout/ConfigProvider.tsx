import { ConfigProvider } from "antd";
import { colorsEnum } from "../../app/models/courtiers/common/GlobalTheme";

export default function ConfigProv({ content }) {
    return (
        <ConfigProvider
            theme={{
                components: {
                    Timeline: {
                        tailColor: colorsEnum.PrincipalBlue,
                        tailWidth: "1px"
                    },
                },
                token: {
                    colorPrimary: colorsEnum.PrincipalBlue
                },
            }}
        >
            {content}
        </ConfigProvider>
    );
}
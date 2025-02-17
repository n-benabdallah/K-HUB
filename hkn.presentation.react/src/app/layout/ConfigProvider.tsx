import { ConfigProvider } from "antd";
import { colors } from "../../app/models/courtiers/common/GlobalTheme";

export default function ConfigProv({ content }) {
    return (
        <ConfigProvider
            theme={{
                components: {
                    Timeline: {
                        tailColor: colors.PrincipalBlue,
                        tailWidth: "1px"
                    },
                },
                token: {
                    colorPrimary: colors.PrincipalBlue
                },
            }}
        >
            {content}
        </ConfigProvider>
    );
}
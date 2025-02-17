import { ConfigProvider } from "antd";
import { colors } from "../../app/models/courtiers/common/GlobalTheme";

export default function ConfigProv({ content }) {
    return (
        <ConfigProvider
            theme={{
                token: {
                    colorPrimary: colors.PrincipalBlue
                },
            }}
        >
            {content}
        </ConfigProvider>
    );
}
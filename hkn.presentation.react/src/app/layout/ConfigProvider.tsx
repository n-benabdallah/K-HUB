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
                    Tabs: {
                        cardBg: "white",
                        itemSelectedColor: "white",
                        itemColor: "gray",
                        itemHoverColor: colorsEnum.PrincipalBlue,
                        colorBgContainer: colorsEnum.PrincipalBlue
                    },
                },
                token: {
                    colorPrimary: colorsEnum.PrincipalBlue,
                    borderRadiusLG: 0,
                    colorLink: colorsEnum.PrincipalBlue
                },
            }}
        >
            {content}
        </ConfigProvider>
    );
}
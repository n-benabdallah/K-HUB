/// <reference types="vite/client" />

interface ImportMetaEnv {
    readonly API_URL: string
}

interface ImportMeta {
    readonly env: ImportMetaEnv
}

export default defineConfig(() => ({
    // ... other config
    plugins: [svgr({ svgrOptions: { icon: true } })],
}));
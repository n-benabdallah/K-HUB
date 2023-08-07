declare namespace NodeJS {
  interface ProcessEnv {
      NODE_ENV: 'development' | 'production' | 'test'
      PUBLIC_URL: string,
      REACT_APP_API: string
  }
}

export const API_URL: string | undefined = process.env.REACT_APP_API;
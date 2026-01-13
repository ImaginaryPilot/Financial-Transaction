/// <reference types="vite/client" />

interface ImportMetaEnv {
  readonly VITE_BACKEND_URL?: string
  readonly VITE_WARPGATE_TICKET?: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}

const LOCALHOST_HOSTNAMES = new Set(['localhost', '127.0.0.1'])

export const isLocalhost = () => LOCALHOST_HOSTNAMES.has(window.location.hostname)

const WARPGATE_TICKET_STORAGE_KEY = 'warpgate-ticket'

export const getWarpgateTicket = (): string | undefined => {
  const fromUrl = new URLSearchParams(window.location.search).get('warpgate-ticket')
  if (fromUrl) {
    try {
      window.localStorage.setItem(WARPGATE_TICKET_STORAGE_KEY, fromUrl)
    } catch {
      // ignore storage failures (private mode, etc)
    }
    return fromUrl
  }

  try {
    const fromStorage = window.localStorage.getItem(WARPGATE_TICKET_STORAGE_KEY)
    if (fromStorage) return fromStorage
  } catch {
    // ignore storage failures
  }

  return import.meta.env.VITE_WARPGATE_TICKET
}

const normalizeBaseUrl = (rawBaseUrl: string): string => {
  const url = new URL(rawBaseUrl, window.location.origin)
  url.search = ''
  url.hash = ''
  // Keep origin + pathname without trailing slash (unless root)
  const normalized = url.origin + (url.pathname === '/' ? '' : url.pathname.replace(/\/$/, ''))
  return normalized
}

export const getBackendBaseUrl = (): string => {
  const raw = import.meta.env.VITE_BACKEND_URL
  if (raw) return normalizeBaseUrl(raw)

  if (isLocalhost()) return 'http://localhost:8080'

  return window.location.origin
}

export const buildBackendUrl = (path: string, params?: URLSearchParams): string => {
  const url = new URL(path, getBackendBaseUrl())

  if (params) {
    params.forEach((value, key) => {
      if (value !== '') url.searchParams.set(key, value)
    })
  }

  const ticket = getWarpgateTicket()
  if (!isLocalhost() && ticket) {
    url.searchParams.set('warpgate-ticket', ticket)
  }

  return url.toString()
}

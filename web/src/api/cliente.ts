import type { Problema, Tokens } from './tipos'

/** Error de la API con su ProblemDetails, para mostrar un mensaje claro al usuario. */
export class ErrorApi extends Error {
  readonly status: number
  readonly problema: Problema

  constructor(status: number, problema: Problema) {
    super(mensajeDe(status, problema))
    this.status = status
    this.problema = problema
  }
}

function mensajeDe(status: number, p: Problema): string {
  if (p.errors) {
    return Object.values(p.errors).flat().join(' ')
  }
  if (status === 429) {
    return 'Demasiados intentos. Espera un momento y vuelve a probar.'
  }
  return p.detail ?? p.title ?? `Error ${status}`
}

// ---------------------------------------------------------------------------------------------
// Dónde vive cada token:
// - access token: SOLO en memoria (esta variable). Un script malicioso (XSS) no lo encuentra
//   en localStorage, y al recargar la página se pierde.
// - refresh token: en sessionStorage, para recuperar la sesión al recargar. Se borra al cerrar
//   la pestaña y Auth lo rota en cada uso (si lo roban y lo usan, se revoca toda la sesión).
// ---------------------------------------------------------------------------------------------
// La API va bajo /api: así no choca con las rutas de las pantallas (/cargas/5 es una pantalla y también un endpoint).
// nginx (Docker) y Vite (desarrollo) quitan el prefijo y reenvían al Gateway.
const BASE = '/api'
const CLAVE_REFRESH = 'reto.refresh'
let accessToken: string | null = null
let renovando: Promise<boolean> | null = null
let alCerrarSesion: () => void = () => {}

export function guardarTokens(tokens: Tokens): void {
  accessToken = tokens.accessToken
  sessionStorage.setItem(CLAVE_REFRESH, tokens.refreshToken)
}

export function borrarTokens(): void {
  accessToken = null
  sessionStorage.removeItem(CLAVE_REFRESH)
}

export function tokenActual(): string | null {
  return accessToken
}

export function hayRefresh(): boolean {
  return sessionStorage.getItem(CLAVE_REFRESH) !== null
}

/** El AuthContext se suscribe para enterarse si la sesión venció del todo. */
export function alPerderSesion(callback: () => void): void {
  alCerrarSesion = callback
}

async function leerProblema(respuesta: Response): Promise<Problema> {
  try {
    return (await respuesta.json()) as Problema
  } catch {
    return { status: respuesta.status }
  }
}

/** Pide un par de tokens nuevo con el refresh token. Si varias peticiones lo necesitan a la vez, se hace una sola vez. */
export function renovarSesion(): Promise<boolean> {
  renovando ??= (async () => {
    const refreshToken = sessionStorage.getItem(CLAVE_REFRESH)
    if (!refreshToken) {
      return false
    }
    const respuesta = await fetch(`${BASE}/auth/refresh`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ refreshToken }),
    })
    if (!respuesta.ok) {
      borrarTokens()
      return false
    }
    guardarTokens((await respuesta.json()) as Tokens)
    return true
  })().finally(() => {
    renovando = null
  })
  return renovando
}

/**
 * fetch con el token. Si la API responde 401 (token vencido), renueva la sesión
 * y repite la petición UNA sola vez. Si tampoco funciona, la sesión terminó.
 */
export async function api<T>(ruta: string, opciones: RequestInit = {}, reintento = true): Promise<T> {
  const headers = new Headers(opciones.headers)
  if (accessToken) {
    headers.set('Authorization', `Bearer ${accessToken}`)
  }

  const respuesta = await fetch(BASE + ruta, { ...opciones, headers })

  if (respuesta.status === 401 && reintento) {
    if (await renovarSesion()) {
      return api<T>(ruta, opciones, false)
    }
    alCerrarSesion()
  }

  if (!respuesta.ok) {
    throw new ErrorApi(respuesta.status, await leerProblema(respuesta))
  }

  return (respuesta.status === 204 ? undefined : await respuesta.json()) as T
}

/** Login sin token previo. */
export async function iniciarSesion(correo: string, password: string): Promise<Tokens> {
  const respuesta = await fetch(`${BASE}/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ correo, password }),
  })
  if (!respuesta.ok) {
    throw new ErrorApi(respuesta.status, await leerProblema(respuesta))
  }
  const tokens = (await respuesta.json()) as Tokens
  guardarTokens(tokens)
  return tokens
}

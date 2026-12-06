/** Datos del usuario que vienen dentro del JWT. Se leen sin verificar la firma: eso lo hace la API. */
export interface Usuario {
  correo: string
  permisos: string[]
}

export function leerUsuario(accessToken: string): Usuario {
  const payload = accessToken.split('.')[1] ?? ''
  const base64 = payload.replace(/-/g, '+').replace(/_/g, '/')
  const json = decodeURIComponent(
    atob(base64)
      .split('')
      .map((c) => '%' + c.charCodeAt(0).toString(16).padStart(2, '0'))
      .join(''),
  )
  const claims = JSON.parse(json) as { email?: string; permisos?: string | string[] }
  const permisos = claims.permisos === undefined ? [] : Array.isArray(claims.permisos) ? claims.permisos : [claims.permisos]
  return { correo: claims.email ?? '', permisos }
}

import { useCallback, useEffect, useMemo, useState, type ReactNode } from 'react'
import { alPerderSesion, borrarTokens, hayRefresh, iniciarSesion, renovarSesion, tokenActual } from '../api/cliente'
import { SesionContext, type Sesion } from './sesion'
import { leerUsuario, type Usuario } from './token'

export function AuthProvider({ children }: { children: ReactNode }) {
  const [usuario, setUsuario] = useState<Usuario | null>(null)
  const [cargando, setCargando] = useState(hayRefresh())

  const salir = useCallback(() => {
    borrarTokens()
    setUsuario(null)
  }, [])

  // Al recargar, el access token se perdió (vivía en memoria): se recupera con el refresh token.
  useEffect(() => {
    alPerderSesion(salir)
    if (!hayRefresh()) {
      return
    }
    renovarSesion()
      .then((ok) => {
        const token = tokenActual()
        setUsuario(ok && token ? leerUsuario(token) : null)
      })
      .finally(() => setCargando(false))
  }, [salir])

  const entrar = useCallback(async (correo: string, password: string) => {
    const tokens = await iniciarSesion(correo, password)
    setUsuario(leerUsuario(tokens.accessToken))
  }, [])

  const valor = useMemo<Sesion>(
    () => ({
      usuario,
      cargando,
      puedeSubir: usuario?.permisos.includes('cargas:crear') ?? false,
      entrar,
      salir,
    }),
    [usuario, cargando, entrar, salir],
  )

  return <SesionContext.Provider value={valor}>{children}</SesionContext.Provider>
}

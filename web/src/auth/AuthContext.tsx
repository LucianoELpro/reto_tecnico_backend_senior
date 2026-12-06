import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from 'react'
import { alPerderSesion, borrarTokens, hayRefresh, iniciarSesion, renovarSesion, tokenActual } from '../api/cliente'
import { leerUsuario, type Usuario } from './token'

interface Sesion {
  usuario: Usuario | null
  /** true mientras se intenta recuperar la sesión al recargar la página. */
  cargando: boolean
  puedeSubir: boolean
  entrar: (correo: string, password: string) => Promise<void>
  salir: () => void
}

const AuthContext = createContext<Sesion | null>(null)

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

  return <AuthContext.Provider value={valor}>{children}</AuthContext.Provider>
}

export function useAuth(): Sesion {
  const sesion = useContext(AuthContext)
  if (!sesion) {
    throw new Error('useAuth debe usarse dentro de <AuthProvider>.')
  }
  return sesion
}

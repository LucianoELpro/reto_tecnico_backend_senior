import type { ReactNode } from 'react'
import { Navigate, useLocation } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'

/** Sin sesión, lleva al login y recuerda a dónde quería ir el usuario. */
export function RutaProtegida({ children }: { children: ReactNode }) {
  const { usuario, cargando } = useAuth()
  const ubicacion = useLocation()

  if (cargando) {
    return <p className="cargando">Recuperando la sesión…</p>
  }
  if (!usuario) {
    return <Navigate to="/login" replace state={{ desde: ubicacion.pathname }} />
  }
  return <>{children}</>
}

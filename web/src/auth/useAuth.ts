import { useContext } from 'react'
import { SesionContext, type Sesion } from './sesion'

export function useAuth(): Sesion {
  const sesion = useContext(SesionContext)
  if (!sesion) {
    throw new Error('useAuth debe usarse dentro de <AuthProvider>.')
  }
  return sesion
}

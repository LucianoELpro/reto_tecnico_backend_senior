import { Navigate } from 'react-router-dom'
import { useAuth } from '../auth/useAuth'

export function InicioPage() {
  const { puedeSubir } = useAuth()
  return <Navigate to={puedeSubir ? '/subir' : '/historial'} replace />
}

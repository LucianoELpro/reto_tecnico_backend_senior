import { Navigate } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'

/** Pantalla principal: quien puede subir va a la subida; el resto, a su historial. */
export function InicioPage() {
  const { puedeSubir } = useAuth()
  return <Navigate to={puedeSubir ? '/subir' : '/historial'} replace />
}

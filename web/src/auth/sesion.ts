import { createContext } from 'react'
import type { Usuario } from './token'

export interface Sesion {
  usuario: Usuario | null
  /** true mientras se intenta recuperar la sesión al recargar la página. */
  cargando: boolean
  puedeSubir: boolean
  entrar: (correo: string, password: string) => Promise<void>
  salir: () => void
}

export const SesionContext = createContext<Sesion | null>(null)

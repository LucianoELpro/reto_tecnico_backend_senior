import { createContext } from 'react'
import type { Usuario } from './token'

export interface Sesion {
  usuario: Usuario | null
  cargando: boolean
  puedeSubir: boolean
  entrar: (correo: string, password: string) => Promise<void>
  salir: () => void
}

export const SesionContext = createContext<Sesion | null>(null)

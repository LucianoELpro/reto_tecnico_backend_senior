// Contratos de la API tal como los devuelve el Gateway (JSON en camelCase).

export type EstadoCarga =
  | 'Pendiente'
  | 'EnProceso'
  | 'Cargado'
  | 'Finalizado'
  | 'Notificado'
  | 'Rechazada'
  | 'Bloqueada'
  | 'Fallida'

/** Estados en los que la carga ya no cambia: se deja de consultar. */
export const ESTADOS_FINALES: readonly EstadoCarga[] = ['Notificado', 'Rechazada', 'Bloqueada', 'Fallida']

export interface Tokens {
  accessToken: string
  refreshToken: string
  expiraEn: string
}

export interface Paginado<T> {
  items: T[]
  pagina: number
  tamano: number
  total: number
}

export interface CargaResumen {
  idCarga: number
  nombreArchivo: string
  estado: EstadoCarga
  fechaRegistro: string
  fechaFin: string | null
}

export interface Transicion {
  estadoAnterior: EstadoCarga
  estadoNuevo: EstadoCarga
  origen: string
  detalle: string | null
  fecha: string
}

export interface CargaDetalle extends CargaResumen {
  tamanoBytes: number
  historial: Transicion[]
}

export interface ResumenCarga {
  idCarga: number
  leidas: number
  validas: number
  invalidas: number
  vacias: number
  insertadas: number | null
  existentes: number | null
}

export interface Registro {
  codigoProducto: string
  nombreProducto: string
  precio: number
  periodo: string
}

export interface Fallido {
  numeroFila: number
  motivo: string
  datos: Record<string, string | null>
}

/** ProblemDetails (RFC 9457): así responde la API todos sus errores. */
export interface Problema {
  title?: string
  detail?: string
  status?: number
  errors?: Record<string, string[]>
}

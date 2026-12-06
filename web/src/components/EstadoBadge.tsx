import type { EstadoCarga } from '../api/tipos'

const ETIQUETAS: Record<EstadoCarga, string> = {
  Pendiente: 'Pendiente',
  EnProceso: 'En proceso',
  Cargado: 'Cargado',
  Finalizado: 'Finalizado',
  Notificado: 'Notificado',
  Rechazada: 'Rechazada',
  Bloqueada: 'Bloqueada',
  Fallida: 'Fallida',
}

/** El estado de una carga con su color. Se usa en el historial y en el detalle. */
export function EstadoBadge({ estado }: { estado: EstadoCarga }) {
  return <span className={`estado estado-${estado}`}>{ETIQUETAS[estado] ?? estado}</span>
}

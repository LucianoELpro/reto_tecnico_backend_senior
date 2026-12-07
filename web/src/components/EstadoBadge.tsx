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

export function EstadoBadge({ estado }: { estado: EstadoCarga }) {
  return <span className={`estado estado-${estado}`}>{ETIQUETAS[estado] ?? estado}</span>
}

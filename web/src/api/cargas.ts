import { api } from './cliente'
import type { CargaDetalle, CargaResumen, Fallido, Paginado, Registro, ResumenCarga } from './tipos'

// Una función por endpoint del Gateway: las pantallas no arman URLs a mano.

export function subirCarga(archivo: File): Promise<{ idCarga: number }> {
  const formulario = new FormData()
  formulario.append('archivo', archivo)
  return api('/cargas', { method: 'POST', body: formulario })
}

export function listarCargas(pagina: number, tamano: number): Promise<Paginado<CargaResumen>> {
  return api(`/cargas?pagina=${pagina}&tamano=${tamano}`)
}

export function obtenerCarga(idCarga: number): Promise<CargaDetalle> {
  return api(`/cargas/${idCarga}`)
}

export function obtenerResumen(idCarga: number): Promise<ResumenCarga> {
  return api(`/cargas/${idCarga}/resumen`)
}

export function listarRegistros(idCarga: number, pagina: number, tamano: number): Promise<Paginado<Registro>> {
  return api(`/cargas/${idCarga}/registros?pagina=${pagina}&tamano=${tamano}`)
}

export function listarFallidos(idCarga: number, pagina: number, tamano: number): Promise<Paginado<Fallido>> {
  return api(`/cargas/${idCarga}/fallidos?pagina=${pagina}&tamano=${tamano}`)
}

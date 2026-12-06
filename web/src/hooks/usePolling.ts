import { useEffect, useRef } from 'react'

/**
 * Ejecuta `accion` cada `intervaloMs` mientras `activo` sea true.
 * Se usa para seguir el estado de una carga y se detiene solo al llegar a un estado final.
 */
export function usePolling(accion: () => Promise<void> | void, intervaloMs: number, activo: boolean): void {
  // Se guarda la última versión de la acción sin reiniciar el intervalo cada vez que cambia.
  const ultimaAccion = useRef(accion)
  useEffect(() => {
    ultimaAccion.current = accion
  }, [accion])

  useEffect(() => {
    if (!activo) {
      return
    }
    const id = window.setInterval(() => void ultimaAccion.current(), intervaloMs)
    return () => window.clearInterval(id)
  }, [intervaloMs, activo])
}

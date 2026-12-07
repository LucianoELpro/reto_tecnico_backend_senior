import { useEffect, useRef } from 'react'

export function usePolling(accion: () => Promise<void> | void, intervaloMs: number, activo: boolean): void {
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

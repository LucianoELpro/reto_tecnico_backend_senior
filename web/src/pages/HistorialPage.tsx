import { useCallback, useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { listarCargas } from '../api/cargas'
import { ESTADOS_FINALES, type CargaResumen, type Paginado } from '../api/tipos'
import { EstadoBadge } from '../components/EstadoBadge'
import { TablaPaginada, type Columna } from '../components/TablaPaginada'
import { formatearFecha } from '../formato'
import { usePolling } from '../hooks/usePolling'

const TAMANO = 10

const COLUMNAS: Columna<CargaResumen>[] = [
  { titulo: 'Carga', celda: (c) => <Link to={`/cargas/${c.idCarga}`}>#{c.idCarga}</Link> },
  { titulo: 'Archivo', celda: (c) => c.nombreArchivo },
  { titulo: 'Estado', celda: (c) => <EstadoBadge estado={c.estado} /> },
  { titulo: 'Registrada', celda: (c) => formatearFecha(c.fechaRegistro) },
  { titulo: 'Terminó', celda: (c) => formatearFecha(c.fechaFin) },
]

export function HistorialPage() {
  const [pagina, setPagina] = useState(1)
  const [datos, setDatos] = useState<Paginado<CargaResumen> | null>(null)
  const [error, setError] = useState<string | null>(null)

  const cargar = useCallback(async () => {
    try {
      setDatos(await listarCargas(pagina, TAMANO))
      setError(null)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'No se pudo cargar el historial.')
    }
  }, [pagina])

  useEffect(() => {
    let vigente = true
    listarCargas(pagina, TAMANO)
      .then((d) => vigente && setDatos(d))
      .catch((e: unknown) => vigente && setError(e instanceof Error ? e.message : 'No se pudo cargar el historial.'))
    return () => {
      vigente = false
    }
  }, [pagina])

  // Si alguna carga de la página sigue en curso, se refresca sola cada 2 s.
  const hayEnCurso = datos?.items.some((c) => !ESTADOS_FINALES.includes(c.estado)) ?? false
  usePolling(cargar, 2000, hayEnCurso)

  return (
    <div className="pila">
      <div>
        <h1>Historial de cargas</h1>
        <p className="subtitulo">Tus archivos, del más reciente al más antiguo.</p>
      </div>
      {error && (
        <p className="mensaje-error" role="alert">
          {error}
        </p>
      )}
      <section className="tarjeta">
        {datos ? (
          <TablaPaginada
            columnas={COLUMNAS}
            filas={datos.items}
            clave={(c) => c.idCarga}
            pagina={datos.pagina}
            tamano={datos.tamano}
            total={datos.total}
            onPagina={setPagina}
            vacio="Todavía no has subido ningún archivo."
          />
        ) : (
          <p className="cargando">Cargando…</p>
        )}
      </section>
    </div>
  )
}

import { useCallback, useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { listarFallidos, listarRegistros, obtenerCarga, obtenerResumen } from '../api/cargas'
import { ErrorApi } from '../api/cliente'
import {
  ESTADOS_FINALES,
  type CargaDetalle,
  type Fallido,
  type Paginado,
  type Registro,
  type ResumenCarga,
} from '../api/tipos'
import { EstadoBadge } from '../components/EstadoBadge'
import { TablaPaginada, type Columna } from '../components/TablaPaginada'
import { formatearBytes, formatearFecha, formatearPrecio } from '../formato'
import { usePolling } from '../hooks/usePolling'

const TAMANO = 20

const COLUMNAS_REGISTROS: Columna<Registro>[] = [
  { titulo: 'Código', celda: (r) => r.codigoProducto },
  { titulo: 'Producto', celda: (r) => r.nombreProducto },
  { titulo: 'Periodo', celda: (r) => r.periodo },
  { titulo: 'Precio', celda: (r) => formatearPrecio(r.precio), numerica: true },
]

const COLUMNAS_FALLIDOS: Columna<Fallido>[] = [
  { titulo: 'Fila', celda: (f) => f.numeroFila, numerica: true },
  { titulo: 'Motivo', celda: (f) => f.motivo },
  {
    titulo: 'Datos',
    celda: (f) =>
      ['periodo', 'codigoProducto', 'nombreProducto', 'precio'].map((k) => f.datos[k] ?? '∅').join(' · '),
  },
]

type Pestana = 'registros' | 'fallidos'

export function DetallePage() {
  const idCarga = Number(useParams().idCarga)
  const [carga, setCarga] = useState<CargaDetalle | null>(null)
  const [resumen, setResumen] = useState<ResumenCarga | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [pestana, setPestana] = useState<Pestana>('registros')
  const [pagina, setPagina] = useState(1)
  const [registros, setRegistros] = useState<Paginado<Registro> | null>(null)
  const [fallidos, setFallidos] = useState<Paginado<Fallido> | null>(null)

  const esFinal = carga ? ESTADOS_FINALES.includes(carga.estado) : false

  const cargarCarga = useCallback(async () => {
    try {
      setCarga(await obtenerCarga(idCarga))
      setError(null)
    } catch (e) {
      setError(e instanceof ErrorApi && e.status === 404 ? 'La carga no existe.' : e instanceof Error ? e.message : 'Error')
    }
  }, [idCarga])

  // El resumen existe cuando Carga Masiva terminó de leer el archivo (antes responde 404).
  const cargarResumen = useCallback(async () => {
    try {
      setResumen(await obtenerResumen(idCarga))
    } catch {
      setResumen(null)
    }
  }, [idCarga])

  useEffect(() => {
    let vigente = true
    obtenerCarga(idCarga)
      .then((c) => vigente && setCarga(c))
      .catch((e: unknown) => vigente && setError(e instanceof ErrorApi && e.status === 404 ? 'La carga no existe.' : 'No se pudo cargar la carga.'))
    obtenerResumen(idCarga)
      .then((r) => vigente && setResumen(r))
      .catch(() => undefined)
    return () => {
      vigente = false
    }
  }, [idCarga])

  // Mientras la carga avanza, se consulta cada 2 s. Al llegar a un estado final, se deja de consultar.
  usePolling(
    async () => {
      await cargarCarga()
      await cargarResumen()
    },
    2000,
    !!carga && !esFinal,
  )

  useEffect(() => {
    if (!resumen) {
      return
    }
    const peticion =
      pestana === 'registros'
        ? listarRegistros(idCarga, pagina, TAMANO).then(setRegistros)
        : listarFallidos(idCarga, pagina, TAMANO).then(setFallidos)
    peticion.catch(() => undefined)
  }, [idCarga, pestana, pagina, resumen])

  if (error) {
    return (
      <div className="pila">
        <p className="mensaje-error" role="alert">
          {error}
        </p>
        <Link to="/historial">Volver al historial</Link>
      </div>
    )
  }

  if (!carga) {
    return <p className="cargando">Cargando…</p>
  }

  const cifras: [string, number | null][] = resumen
    ? [
        ['Leídas', resumen.leidas],
        ['Insertadas', resumen.insertadas],
        ['Existentes', resumen.existentes],
        ['Inválidas', resumen.invalidas],
        ['Vacías', resumen.vacias],
      ]
    : []

  return (
    <div className="pila">
      <div className="titulo-detalle">
        <div>
          <Link to="/historial">← Historial</Link>
          <h1>
            Carga #{carga.idCarga} <EstadoBadge estado={carga.estado} />
          </h1>
          <p className="subtitulo">
            {carga.nombreArchivo} · {formatearBytes(carga.tamanoBytes)} · registrada {formatearFecha(carga.fechaRegistro)}
            {carga.fechaFin && ` · terminó ${formatearFecha(carga.fechaFin)}`}
          </p>
        </div>
        {!esFinal && <span className="en-vivo">Actualizando…</span>}
      </div>

      {cifras.length > 0 && (
        <section className="cifras" aria-label="Resumen">
          {cifras.map(([nombre, valor]) => (
            <div key={nombre} className="cifra">
              <strong>{valor ?? '—'}</strong>
              <span>{nombre}</span>
            </div>
          ))}
        </section>
      )}

      <div className="columnas-detalle">
        <section className="tarjeta">
          <h2>Historial de estados</h2>
          {carga.historial.length === 0 ? (
            <p className="vacio">Esperando a que Carga Masiva tome el archivo…</p>
          ) : (
            <ol className="linea-tiempo">
              {carga.historial.map((t) => (
                <li key={`${t.fecha}-${t.estadoNuevo}`}>
                  <EstadoBadge estado={t.estadoNuevo} />
                  <span className="tenue">
                    {formatearFecha(t.fecha)} · {t.origen}
                  </span>
                  {t.detalle && <p>{t.detalle}</p>}
                </li>
              ))}
            </ol>
          )}
        </section>

        <section className="tarjeta">
          <div className="pestanas" role="tablist">
            {(['registros', 'fallidos'] as const).map((p) => (
              <button
                key={p}
                type="button"
                role="tab"
                aria-selected={pestana === p}
                className={pestana === p ? 'activa' : undefined}
                onClick={() => {
                  setPestana(p)
                  setPagina(1)
                }}
              >
                {p === 'registros' ? 'Registros insertados' : 'Filas con observaciones'}
              </button>
            ))}
          </div>
          {!resumen ? (
            <p className="vacio">Los resultados aparecen cuando termine el procesamiento.</p>
          ) : pestana === 'registros' && registros ? (
            <TablaPaginada
              columnas={COLUMNAS_REGISTROS}
              filas={registros.items}
              clave={(r) => r.codigoProducto}
              pagina={registros.pagina}
              tamano={registros.tamano}
              total={registros.total}
              onPagina={setPagina}
              vacio="Esta carga no insertó productos."
            />
          ) : pestana === 'fallidos' && fallidos ? (
            <TablaPaginada
              columnas={COLUMNAS_FALLIDOS}
              filas={fallidos.items}
              clave={(f) => f.numeroFila}
              pagina={fallidos.pagina}
              tamano={fallidos.tamano}
              total={fallidos.total}
              onPagina={setPagina}
              vacio="Todas las filas entraron sin observaciones."
            />
          ) : (
            <p className="cargando">Cargando…</p>
          )}
        </section>
      </div>
    </div>
  )
}

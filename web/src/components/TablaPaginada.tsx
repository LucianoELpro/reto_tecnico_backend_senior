import type { ReactNode } from 'react'

export interface Columna<T> {
  titulo: string
  celda: (fila: T) => ReactNode
  numerica?: boolean
}

interface Props<T> {
  columnas: Columna<T>[]
  filas: T[]
  clave: (fila: T) => string | number
  pagina: number
  tamano: number
  total: number
  onPagina: (pagina: number) => void
  vacio: string
}

/** Tabla genérica con paginación. La usan el historial, los registros y los fallidos. */
export function TablaPaginada<T>({ columnas, filas, clave, pagina, tamano, total, onPagina, vacio }: Props<T>) {
  const paginas = Math.max(1, Math.ceil(total / tamano))

  if (total === 0) {
    return <p className="vacio">{vacio}</p>
  }

  return (
    <div className="tabla-paginada">
      <div className="desplazable">
        <table>
          <thead>
            <tr>
              {columnas.map((c) => (
                <th key={c.titulo} className={c.numerica ? 'numero' : undefined}>
                  {c.titulo}
                </th>
              ))}
            </tr>
          </thead>
          <tbody>
            {filas.map((fila) => (
              <tr key={clave(fila)}>
                {columnas.map((c) => (
                  <td key={c.titulo} data-columna={c.titulo} className={c.numerica ? 'numero' : undefined}>
                    {c.celda(fila)}
                  </td>
                ))}
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <div className="paginacion">
        <span>
          {total} en total · página {pagina} de {paginas}
        </span>
        <button type="button" className="boton secundario" disabled={pagina <= 1} onClick={() => onPagina(pagina - 1)}>
          Anterior
        </button>
        <button type="button" className="boton secundario" disabled={pagina >= paginas} onClick={() => onPagina(pagina + 1)}>
          Siguiente
        </button>
      </div>
    </div>
  )
}

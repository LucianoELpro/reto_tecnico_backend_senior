import { useRef, useState, type ChangeEvent, type DragEvent, type FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import { subirCarga } from '../api/cargas'
import { formatearBytes } from '../formato'

const TAMANO_MAXIMO = 10 * 1024 * 1024

/** Valida antes de enviar: mejor avisar ya que esperar el 400 de la API (que igual valida). */
function validar(archivo: File): string | null {
  if (!archivo.name.toLowerCase().endsWith('.xlsx')) {
    return 'Solo se aceptan archivos Excel (.xlsx).'
  }
  if (archivo.size === 0) {
    return 'El archivo está vacío.'
  }
  if (archivo.size > TAMANO_MAXIMO) {
    return `El archivo pesa ${formatearBytes(archivo.size)}; el máximo es 10 MB.`
  }
  return null
}

export function SubidaPage() {
  const navegar = useNavigate()
  const entrada = useRef<HTMLInputElement>(null)
  const [archivo, setArchivo] = useState<File | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [enviando, setEnviando] = useState(false)
  const [arrastrando, setArrastrando] = useState(false)

  function elegir(nuevo: File | undefined) {
    if (!nuevo) {
      return
    }
    setArchivo(nuevo)
    setError(validar(nuevo))
  }

  function alSoltar(evento: DragEvent) {
    evento.preventDefault()
    setArrastrando(false)
    elegir(evento.dataTransfer.files[0])
  }

  async function enviar(evento: FormEvent) {
    evento.preventDefault()
    if (!archivo || validar(archivo)) {
      return
    }
    setEnviando(true)
    setError(null)
    try {
      const { idCarga } = await subirCarga(archivo)
      navegar(`/cargas/${idCarga}`)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'No se pudo subir el archivo.')
    } finally {
      setEnviando(false)
    }
  }

  return (
    <div className="pila">
      <div>
        <h1>Subir archivo</h1>
        <p className="subtitulo">
          Excel (.xlsx) de hasta 10 MB con las columnas Periodo, CodigoProducto, NombreProducto y Precio.
        </p>
      </div>
      <form className="tarjeta pila" onSubmit={enviar}>
        <div
          className={`zona-archivo${arrastrando ? ' arrastrando' : ''}`}
          onDragOver={(e) => {
            e.preventDefault()
            setArrastrando(true)
          }}
          onDragLeave={() => setArrastrando(false)}
          onDrop={alSoltar}
        >
          <p>{archivo ? `${archivo.name} · ${formatearBytes(archivo.size)}` : 'Arrastra el archivo aquí'}</p>
          <button type="button" className="boton secundario" onClick={() => entrada.current?.click()}>
            {archivo ? 'Elegir otro' : 'Elegir archivo'}
          </button>
          <input
            ref={entrada}
            id="archivo"
            type="file"
            accept=".xlsx,application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            hidden
            onChange={(e: ChangeEvent<HTMLInputElement>) => elegir(e.target.files?.[0])}
          />
        </div>
        {error && (
          <p className="mensaje-error" role="alert">
            {error}
          </p>
        )}
        <div>
          <button type="submit" className="boton" disabled={!archivo || !!error || enviando}>
            {enviando ? 'Subiendo…' : 'Subir y procesar'}
          </button>
        </div>
      </form>
    </div>
  )
}

const fechaHora = new Intl.DateTimeFormat('es', { dateStyle: 'short', timeStyle: 'medium' })
const moneda = new Intl.NumberFormat('es', { minimumFractionDigits: 2, maximumFractionDigits: 2 })

export function formatearFecha(iso: string | null | undefined): string {
  return iso ? fechaHora.format(new Date(iso)) : '—'
}

export function formatearPrecio(valor: number): string {
  return moneda.format(valor)
}

export function formatearBytes(bytes: number): string {
  if (bytes < 1024) {
    return `${bytes} B`
  }
  if (bytes < 1024 * 1024) {
    return `${(bytes / 1024).toFixed(1)} KB`
  }
  return `${(bytes / 1024 / 1024).toFixed(1)} MB`
}

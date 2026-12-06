import { NavLink, Outlet } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'

export function Layout() {
  const { usuario, puedeSubir, salir } = useAuth()

  return (
    <>
      <header className="cabecera">
        <div className="contenedor">
          <NavLink to="/" className="marca">
            Carga masiva
          </NavLink>
          <nav className="navegacion" aria-label="Principal">
            {puedeSubir && <NavLink to="/subir">Subir archivo</NavLink>}
            <NavLink to="/historial">Historial</NavLink>
          </nav>
          <span className="usuario">{usuario?.correo}</span>
          <button type="button" className="boton secundario" onClick={salir}>
            Salir
          </button>
        </div>
      </header>
      <main className="contenedor">
        <Outlet />
      </main>
    </>
  )
}

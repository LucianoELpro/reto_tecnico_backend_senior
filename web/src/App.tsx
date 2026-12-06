import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom'
import { AuthProvider } from './auth/AuthContext'
import { Layout } from './components/Layout'
import { RutaProtegida } from './components/RutaProtegida'
import { DetallePage } from './pages/DetallePage'
import { HistorialPage } from './pages/HistorialPage'
import { InicioPage } from './pages/InicioPage'
import { LoginPage } from './pages/LoginPage'
import { SubidaPage } from './pages/SubidaPage'

export default function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          <Route path="/login" element={<LoginPage />} />
          <Route
            element={
              <RutaProtegida>
                <Layout />
              </RutaProtegida>
            }
          >
            <Route index element={<InicioPage />} />
            <Route path="/subir" element={<SubidaPage />} />
            <Route path="/historial" element={<HistorialPage />} />
            <Route path="/cargas/:idCarga" element={<DetallePage />} />
          </Route>
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  )
}

import { Route, Routes } from 'react-router'
import AuthProvider from './auth/AuthProvider.jsx'
import Layout from './components/Layout.jsx'
import HomePage from './pages/HomePage.jsx'
import ProjectsPage from './pages/ProjectsPage.jsx'
import ProjectDetailPage from './pages/ProjectDetailPage.jsx'
import ProjectFormPage from './pages/ProjectFormPage.jsx'
import BlogpostsPage from './pages/BlogpostsPage.jsx'
import BlogpostDetailPage from './pages/BlogpostDetailPage.jsx'
import BlogpostFormPage from './pages/BlogpostFormPage.jsx'
import LoginPage from './pages/LoginPage.jsx'
import RegisterPage from './pages/RegisterPage.jsx'
import NotFoundPage from './pages/NotFoundPage.jsx'

// Hoofdcomponent: welke pagina hoort bij welke URL?
// AuthProvider zorgt dat elke pagina weet wie er ingelogd is.
export default function App() {
  return (
    <AuthProvider>
      <Layout>
        <Routes>
          <Route path="/" element={<HomePage />} />

          <Route path="/projects" element={<ProjectsPage />} />
          <Route path="/projects/new" element={<ProjectFormPage />} />
          <Route path="/projects/:id" element={<ProjectDetailPage />} />
          <Route path="/projects/:id/edit" element={<ProjectFormPage />} />

          <Route path="/blog" element={<BlogpostsPage />} />
          <Route path="/blog/new" element={<BlogpostFormPage />} />
          <Route path="/blog/:id" element={<BlogpostDetailPage />} />
          <Route path="/blog/:id/edit" element={<BlogpostFormPage />} />

          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />

          {/* Elke andere URL: nette "niet gevonden"-pagina */}
          <Route path="*" element={<NotFoundPage />} />
        </Routes>
      </Layout>
    </AuthProvider>
  )
}

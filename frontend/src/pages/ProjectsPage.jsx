import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { getProjects } from '../api/projects.js'
import { useAuth } from '../auth/useAuth.js'
import ProjectCard from '../components/ProjectCard.jsx'
import Melding from '../components/Melding.jsx'

// Overzicht van alle projecten (GET /api/projects). Iedereen mag dit zien.
export default function ProjectsPage() {
  const { canEdit } = useAuth()
  const [projects, setProjects] = useState([])
  const [status, setStatus] = useState('loading')   // loading | success | error

  // Eén keer ophalen als de pagina verschijnt.
  useEffect(() => {
    const controller = new AbortController()
    getProjects(controller.signal)
      .then((data) => {
        setProjects(data)
        setStatus('success')
      })
      .catch((error) => {
        if (error.name !== 'AbortError') setStatus('error')
      })
    return () => controller.abort()                  // pagina weg? verzoek annuleren
  }, [])

  return (
    <>
      <Melding />
      <h2>Projecten</h2>
      {canEdit && <p><Link className="knop" to="/projects/new">+ Nieuw project</Link></p>}

      {status === 'loading' && <p role="status">Projecten laden…</p>}
      {status === 'error' && <p role="alert" className="melding fout">De projecten konden niet worden opgehaald. Draait de API?</p>}
      {status === 'success' && projects.length === 0 && <p>Er zijn nog geen projecten.</p>}
      {status === 'success' && projects.length > 0 && (
        <div className="lijst">
          {projects.map((p) => <ProjectCard key={p.id} project={p} />)}
        </div>
      )}
    </>
  )
}

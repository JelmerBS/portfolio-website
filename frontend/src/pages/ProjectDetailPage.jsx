import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { deleteProject, getProject } from '../api/projects.js'
import { useAuth } from '../auth/useAuth.js'
import Melding from '../components/Melding.jsx'

// Detail van één project (GET /api/projects/{id}).
export default function ProjectDetailPage() {
  const { id } = useParams()                        // id uit de URL, bijv. /projects/5 -> "5"
  const { canEdit } = useAuth()
  const navigate = useNavigate()
  // We onthouden bij WELK id het resultaat hoort.
  const [result, setResult] = useState({ id: null, status: 'loading', project: null })
  const [actieFout, setActieFout] = useState('')

  useEffect(() => {
    const controller = new AbortController()
    getProject(id, controller.signal)
      .then((project) => setResult({ id, status: 'success', project }))
      .catch((error) => {
        if (error.name === 'AbortError') return     // oud verzoek, negeren
        setResult({ id, status: error.status === 404 ? 'notfound' : 'error', project: null })
      })
    // Klikt de bezoeker snel naar een ander id? Dan wordt dit oude verzoek geannuleerd,
    // zodat het antwoord van een eerder verzoek nooit het nieuwe item overschrijft.
    return () => controller.abort()
  }, [id])

  // Hoort het resultaat nog bij een vorig id? Dan zijn we nog aan het laden.
  const status = result.id === id ? result.status : 'loading'
  const project = result.project

  async function handleDelete() {
    if (!window.confirm(`Weet je zeker dat je "${project.titel}" wilt verwijderen?`)) return
    try {
      await deleteProject(id)
      navigate('/projects', { state: { melding: `Project "${project.titel}" is verwijderd.` } })
    } catch (error) {
      setActieFout(error.message)                   // bijv. de uitleg bij 401 of 403
    }
  }

  if (status === 'loading') return <p role="status">Project laden…</p>
  if (status === 'notfound') return <><p role="alert" className="melding fout">Project {id} bestaat niet.</p><Link to="/projects">← Terug naar projecten</Link></>
  if (status === 'error') return <p role="alert" className="melding fout">Het project kon niet worden opgehaald.</p>

  return (
    <article>
      <Melding />
      <h2>{project.titel}</h2>
      <p className="klein">{project.categorie} · {project.datum.slice(0, 10)}</p>
      <p>{project.beschrijving}</p>
      {project.gitHubUrl && <p><a href={project.gitHubUrl}>Bekijk op GitHub</a></p>}

      {actieFout && <p role="alert" className="melding fout">{actieFout}</p>}
      {canEdit && (
        <p className="acties">
          <Link className="knop" to={`/projects/${id}/edit`}>Wijzigen</Link>
          <button type="button" className="gevaar" onClick={handleDelete}>Verwijderen</button>
        </p>
      )}
      <p><Link to="/projects">← Terug naar projecten</Link></p>
    </article>
  )
}

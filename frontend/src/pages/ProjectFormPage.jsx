import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { createProject, getProject, updateProject } from '../api/projects.js'
import { useAuth } from '../auth/useAuth.js'
import ProjectForm from '../components/ProjectForm.jsx'

// Eén pagina voor nieuw (/projects/new) én wijzigen (/projects/5/edit).
export default function ProjectFormPage() {
  const { id } = useParams()                        // undefined bij "nieuw"
  const isNieuw = id === undefined
  const { user, canEdit } = useAuth()
  const navigate = useNavigate()

  const [bestaand, setBestaand] = useState({ id: null, status: 'loading', project: null })
  const [foutmelding, setFoutmelding] = useState('')
  const [serverFouten, setServerFouten] = useState({})
  const [bezig, setBezig] = useState(false)

  // Bij wijzigen: eerst het bestaande project ophalen om het formulier te vullen.
  useEffect(() => {
    if (isNieuw) return
    const controller = new AbortController()
    getProject(id, controller.signal)
      .then((project) => setBestaand({ id, status: 'success', project }))
      .catch((error) => {
        if (error.name !== 'AbortError') setBestaand({ id, status: error.status === 404 ? 'notfound' : 'error', project: null })
      })
    return () => controller.abort()
  }, [id, isNieuw])

  async function opslaan(data) {
    setBezig(true)
    setFoutmelding('')
    setServerFouten({})
    try {
      const opgeslagen = isNieuw ? await createProject(data) : await updateProject(id, data)
      const doelId = isNieuw ? opgeslagen.id : id
      navigate(`/projects/${doelId}`, { state: { melding: isNieuw ? 'Project toegevoegd.' : 'Project gewijzigd.' } })
    } catch (error) {
      setFoutmelding(error.message)                 // 400, 401 of 403 met uitleg
      setServerFouten(error.fieldErrors ?? {})
    } finally {
      setBezig(false)
    }
  }

  const status = isNieuw ? 'success' : (bestaand.id === id ? bestaand.status : 'loading')
  if (status === 'loading') return <p role="status">Project laden…</p>
  if (status === 'notfound') return <p role="alert" className="melding fout">Project {id} bestaat niet.</p>
  if (status === 'error') return <p role="alert" className="melding fout">Het project kon niet worden opgehaald.</p>

  return (
    <>
      <h2>{isNieuw ? 'Nieuw project' : 'Project wijzigen'}</h2>
      {/* We blokkeren het formulier niet: zo zie je dat de API zelf 401/403 geeft. */}
      {!canEdit && (
        <p className="melding info">
          {user ? 'Je bent ingelogd als Gast.' : 'Je bent niet ingelogd.'} Alleen Editor en Admin mogen opslaan; de API zal dit weigeren.
        </p>
      )}
      {foutmelding && <p role="alert" className="melding fout">{foutmelding}</p>}
      <ProjectForm beginwaarden={bestaand.project} onOpslaan={opslaan} serverFouten={serverFouten} bezig={bezig} />
      <p><Link to={isNieuw ? '/projects' : `/projects/${id}`}>Annuleren</Link></p>
    </>
  )
}

import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { createBlogpost, getBlogpost, updateBlogpost } from '../api/blogposts.js'
import { useAuth } from '../auth/useAuth.js'
import BlogpostForm from '../components/BlogpostForm.jsx'

// Eén pagina voor nieuw (/blog/new) én wijzigen (/blog/5/edit). Zelfde opbouw als ProjectFormPage.
export default function BlogpostFormPage() {
  const { id } = useParams()
  const isNieuw = id === undefined
  const { user, canEdit } = useAuth()
  const navigate = useNavigate()

  const [bestaand, setBestaand] = useState({ id: null, status: 'loading', blogpost: null })
  const [foutmelding, setFoutmelding] = useState('')
  const [serverFouten, setServerFouten] = useState({})
  const [bezig, setBezig] = useState(false)

  useEffect(() => {
    if (isNieuw) return
    const controller = new AbortController()
    getBlogpost(id, controller.signal)
      .then((blogpost) => setBestaand({ id, status: 'success', blogpost }))
      .catch((error) => {
        if (error.name !== 'AbortError') setBestaand({ id, status: error.status === 404 ? 'notfound' : 'error', blogpost: null })
      })
    return () => controller.abort()
  }, [id, isNieuw])

  async function opslaan(data) {
    setBezig(true)
    setFoutmelding('')
    setServerFouten({})
    try {
      const opgeslagen = isNieuw ? await createBlogpost(data) : await updateBlogpost(id, data)
      const doelId = isNieuw ? opgeslagen.id : id
      navigate(`/blog/${doelId}`, { state: { melding: isNieuw ? 'Blogpost toegevoegd.' : 'Blogpost gewijzigd.' } })
    } catch (error) {
      setFoutmelding(error.message)
      setServerFouten(error.fieldErrors ?? {})
    } finally {
      setBezig(false)
    }
  }

  const status = isNieuw ? 'success' : (bestaand.id === id ? bestaand.status : 'loading')
  if (status === 'loading') return <p role="status">Blogpost laden…</p>
  if (status === 'notfound') return <p role="alert" className="melding fout">Blogpost {id} bestaat niet.</p>
  if (status === 'error') return <p role="alert" className="melding fout">De blogpost kon niet worden opgehaald.</p>

  return (
    <>
      <h2>{isNieuw ? 'Nieuwe blogpost' : 'Blogpost wijzigen'}</h2>
      {!canEdit && (
        <p className="melding info">
          {user ? 'Je bent ingelogd als Gast.' : 'Je bent niet ingelogd.'} Alleen Editor en Admin mogen opslaan; de API zal dit weigeren.
        </p>
      )}
      {foutmelding && <p role="alert" className="melding fout">{foutmelding}</p>}
      <BlogpostForm beginwaarden={bestaand.blogpost} onOpslaan={opslaan} serverFouten={serverFouten} bezig={bezig} />
      <p><Link to={isNieuw ? '/blog' : `/blog/${id}`}>Annuleren</Link></p>
    </>
  )
}

import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { deleteBlogpost, getBlogpost } from '../api/blogposts.js'
import { useAuth } from '../auth/useAuth.js'
import Melding from '../components/Melding.jsx'

// Detail van één blogpost (GET /api/blogposts/{id}). Zelfde opbouw als ProjectDetailPage.
export default function BlogpostDetailPage() {
  const { id } = useParams()
  const { canEdit } = useAuth()
  const navigate = useNavigate()
  const [result, setResult] = useState({ id: null, status: 'loading', blogpost: null })
  const [actieFout, setActieFout] = useState('')

  useEffect(() => {
    const controller = new AbortController()
    getBlogpost(id, controller.signal)
      .then((blogpost) => setResult({ id, status: 'success', blogpost }))
      .catch((error) => {
        if (error.name === 'AbortError') return
        setResult({ id, status: error.status === 404 ? 'notfound' : 'error', blogpost: null })
      })
    return () => controller.abort()
  }, [id])

  const status = result.id === id ? result.status : 'loading'
  const blogpost = result.blogpost

  async function handleDelete() {
    if (!window.confirm(`Weet je zeker dat je "${blogpost.titel}" wilt verwijderen?`)) return
    try {
      await deleteBlogpost(id)
      navigate('/blog', { state: { melding: `Blogpost "${blogpost.titel}" is verwijderd.` } })
    } catch (error) {
      setActieFout(error.message)
    }
  }

  if (status === 'loading') return <p role="status">Blogpost laden…</p>
  if (status === 'notfound') return <><p role="alert" className="melding fout">Blogpost {id} bestaat niet.</p><Link to="/blog">← Terug naar de blog</Link></>
  if (status === 'error') return <p role="alert" className="melding fout">De blogpost kon niet worden opgehaald.</p>

  return (
    <article>
      <Melding />
      <h2>{blogpost.titel}</h2>
      <p className="klein">Gepubliceerd op {blogpost.publicatiedatum.slice(0, 10)}</p>
      <p className="inhoud">{blogpost.inhoud}</p>

      {actieFout && <p role="alert" className="melding fout">{actieFout}</p>}
      {canEdit && (
        <p className="acties">
          <Link className="knop" to={`/blog/${id}/edit`}>Wijzigen</Link>
          <button type="button" className="gevaar" onClick={handleDelete}>Verwijderen</button>
        </p>
      )}
      <p><Link to="/blog">← Terug naar de blog</Link></p>
    </article>
  )
}

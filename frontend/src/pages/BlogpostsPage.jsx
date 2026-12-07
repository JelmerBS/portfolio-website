import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { getBlogposts } from '../api/blogposts.js'
import { useAuth } from '../auth/useAuth.js'
import BlogpostCard from '../components/BlogpostCard.jsx'
import Melding from '../components/Melding.jsx'

// Overzicht van alle blogposts (GET /api/blogposts). Iedereen mag dit zien.
export default function BlogpostsPage() {
  const { canEdit } = useAuth()
  const [blogposts, setBlogposts] = useState([])
  const [status, setStatus] = useState('loading')

  useEffect(() => {
    const controller = new AbortController()
    getBlogposts(controller.signal)
      .then((data) => {
        setBlogposts(data)
        setStatus('success')
      })
      .catch((error) => {
        if (error.name !== 'AbortError') setStatus('error')
      })
    return () => controller.abort()
  }, [])

  return (
    <>
      <Melding />
      <h2>Blog</h2>
      {canEdit && <p><Link className="knop" to="/blog/new">+ Nieuwe blogpost</Link></p>}

      {status === 'loading' && <p role="status">Blogposts laden…</p>}
      {status === 'error' && <p role="alert" className="melding fout">De blogposts konden niet worden opgehaald. Draait de API?</p>}
      {status === 'success' && blogposts.length === 0 && <p>Er zijn nog geen blogposts.</p>}
      {status === 'success' && blogposts.length > 0 && (
        <div className="lijst">
          {blogposts.map((b) => <BlogpostCard key={b.id} blogpost={b} />)}
        </div>
      )}
    </>
  )
}

import { Link } from 'react-router'

// Vangt elke onbekende URL af (Route path="*").
export default function NotFoundPage() {
  return (
    <>
      <h2>Pagina niet gevonden</h2>
      <p>Deze pagina bestaat niet.</p>
      <p><Link to="/">← Naar de homepagina</Link></p>
    </>
  )
}

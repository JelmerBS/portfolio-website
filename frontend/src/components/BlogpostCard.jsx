import { Link } from 'react-router'

// Eén blogpost in de lijst. We tonen alleen het begin van de inhoud.
export default function BlogpostCard({ blogpost }) {
  const kort = blogpost.inhoud.length > 150 ? blogpost.inhoud.slice(0, 150) + '…' : blogpost.inhoud
  return (
    <article className="kaart">
      <h3><Link to={`/blog/${blogpost.id}`}>{blogpost.titel}</Link></h3>
      <p className="klein">{blogpost.publicatiedatum.slice(0, 10)}</p>
      <p>{kort}</p>
    </article>
  )
}

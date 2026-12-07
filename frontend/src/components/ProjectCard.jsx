import { Link } from 'react-router'

// Eén project in de lijst. Gegevens komen binnen via props.
export default function ProjectCard({ project }) {
  return (
    <article className="kaart">
      <h3><Link to={`/projects/${project.id}`}>{project.titel}</Link></h3>
      <p className="klein">{project.categorie} · {project.datum.slice(0, 10)}</p>
      <p>{project.beschrijving}</p>
    </article>
  )
}

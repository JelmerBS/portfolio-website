import { NavLink, useNavigate } from 'react-router'
import { useAuth } from '../auth/useAuth.js'

// Vaste opbouw van elke pagina: header met navigatie, de inhoud (children) en de footer.
export default function Layout({ children }) {
  const { user, authStatus, logout } = useAuth()
  const navigate = useNavigate()

  async function handleLogout() {
    await logout()
    navigate('/', { state: { melding: 'Je bent uitgelogd.' } })
  }

  return (
    <>
      <header>
        <h1>Jelmer van den Bos</h1>
        <nav aria-label="Hoofdnavigatie">
          <NavLink to="/" end>WhoAmI</NavLink>
          <NavLink to="/projects">Projecten</NavLink>
          <NavLink to="/blog">Blog</NavLink>

          {authStatus === 'ready' && (user ? (
            <>
              <span className="gebruiker">{user.email} · {user.roles.join(', ')}</span>
              <button type="button" onClick={handleLogout}>Uitloggen</button>
            </>
          ) : (
            <>
              <NavLink to="/login">Inloggen</NavLink>
              <NavLink to="/register">Registreren</NavLink>
            </>
          ))}
        </nav>
      </header>

      <main>{children}</main>

      <footer>
        <p>Author: Jelmer van den Bos - 2026<br />
          <a href="mailto:jelmer.vandenbos2006@gmail.com">jelmer.vandenbos2006@gmail.com</a></p>
      </footer>
    </>
  )
}

import { useState } from 'react'
import { Link, useNavigate } from 'react-router'
import { useAuth } from '../auth/useAuth.js'
import Veld from '../components/Veld.jsx'
import Melding from '../components/Melding.jsx'

// Inloggen via POST /api/auth/login. De API zet daarna de Identity-cookie.
export default function LoginPage() {
  const { login } = useAuth()
  const navigate = useNavigate()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [fout, setFout] = useState('')
  const [bezig, setBezig] = useState(false)

  async function verstuur(e) {
    e.preventDefault()
    if (!email || !password) {
      setFout('Vul je e-mailadres en wachtwoord in.')
      return
    }
    setBezig(true)
    setFout('')
    try {
      await login({ email, password })
      navigate('/', { state: { melding: 'Je bent ingelogd.' } })
    } catch (error) {
      setFout(error.status === 401 ? 'E-mailadres of wachtwoord klopt niet.' : error.message)
    } finally {
      setBezig(false)
    }
  }

  return (
    <>
      <Melding />
      <h2>Inloggen</h2>
      {fout && <p role="alert" className="melding fout">{fout}</p>}
      <form onSubmit={verstuur} noValidate>
        <Veld id="email" label="E-mailadres" type="email" autoComplete="email" value={email} onChange={(e) => setEmail(e.target.value)} />
        <Veld id="password" label="Wachtwoord" type="password" autoComplete="current-password" value={password} onChange={(e) => setPassword(e.target.value)} />
        <button type="submit" disabled={bezig}>{bezig ? 'Bezig…' : 'Inloggen'}</button>
      </form>
      <p>Nog geen account? <Link to="/register">Registreer</Link></p>
    </>
  )
}

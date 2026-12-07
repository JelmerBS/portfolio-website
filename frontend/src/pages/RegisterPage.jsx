import { useState } from 'react'
import { Link, useNavigate } from 'react-router'
import { register } from '../api/auth.js'
import Veld from '../components/Veld.jsx'

// Registreren via POST /api/auth/register. Een nieuw account krijgt altijd de rol Gast.
export default function RegisterPage() {
  const navigate = useNavigate()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [fout, setFout] = useState('')
  const [bezig, setBezig] = useState(false)

  async function verstuur(e) {
    e.preventDefault()
    if (!email || !password) {
      setFout('Vul een e-mailadres en wachtwoord in.')
      return
    }
    setBezig(true)
    setFout('')
    try {
      await register({ email, password })
      navigate('/login', { state: { melding: 'Account aangemaakt met de rol Gast. Log nu in.' } })
    } catch (error) {
      setFout(error.message)                       // bijv. de wachtwoordeisen van Identity
    } finally {
      setBezig(false)
    }
  }

  return (
    <>
      <h2>Registreren</h2>
      <p className="klein">Wachtwoord: minstens 6 tekens, met een hoofdletter, kleine letter, cijfer en leesteken.</p>
      {fout && <p role="alert" className="melding fout">{fout}</p>}
      <form onSubmit={verstuur} noValidate>
        <Veld id="email" label="E-mailadres" type="email" autoComplete="email" value={email} onChange={(e) => setEmail(e.target.value)} />
        <Veld id="password" label="Wachtwoord" type="password" autoComplete="new-password" value={password} onChange={(e) => setPassword(e.target.value)} />
        <button type="submit" disabled={bezig}>{bezig ? 'Bezig…' : 'Account aanmaken'}</button>
      </form>
      <p>Al een account? <Link to="/login">Log in</Link></p>
    </>
  )
}

import { useEffect, useState } from 'react'
import * as authApi from '../api/auth.js'
import { AuthContext } from './useAuth.js'

// Houdt bij wie er ingelogd is en deelt dat met de hele app.
export default function AuthProvider({ children }) {
  const [user, setUser] = useState(null)          // { email, roles } of null
  const [authStatus, setAuthStatus] = useState('loading')

  // Vraag de API wie er bij de huidige cookie hoort.
  async function refreshUser() {
    try {
      setUser(await authApi.getMe())
    } catch {
      setUser(null)                               // 401 = niet ingelogd
    } finally {
      setAuthStatus('ready')
    }
  }

  // Bij het laden en na een paginaverversing: is de gebruiker nog ingelogd, en met welke rol?
  useEffect(() => {
    authApi.getMe()
      .then(setUser)
      .catch(() => setUser(null))
      .finally(() => setAuthStatus('ready'))
  }, [])

  async function login(credentials) {
    await authApi.login(credentials)              // API zet de cookie
    await refreshUser()                           // daarna de rollen ophalen
  }

  async function logout() {
    await authApi.logout()                        // API verwijdert de cookie
    setUser(null)
  }

  // Alleen voor het TONEN van beheerknoppen. De API controleert de rol zelf bij elke schrijfactie.
  const canEdit = user?.roles?.some((role) => role === 'Editor' || role === 'Admin') ?? false

  return (
    <AuthContext.Provider value={{ user, authStatus, canEdit, login, logout }}>
      {children}
    </AuthContext.Provider>
  )
}

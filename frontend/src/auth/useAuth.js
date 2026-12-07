import { createContext, useContext } from 'react'

// Context = een "gedeelde doos" waar elke component in kan kijken zonder props door te geven.
export const AuthContext = createContext(null)

// Kort hulpje: const { user, canEdit, login, logout } = useAuth()
export const useAuth = () => useContext(AuthContext)

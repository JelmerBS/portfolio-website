// Centrale functie voor ALLE verzoeken naar de API.
// Componenten roepen nooit zelf fetch aan, maar de functies in projects.js, blogposts.js en auth.js.

// Eigen fouttype: naast de tekst bewaren we de HTTP-status en eventuele fouten per veld.
export class ApiError extends Error {
  constructor(message, status, fieldErrors = {}) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.fieldErrors = fieldErrors
  }
}

// Begrijpelijke uitleg per statuscode (de opdracht vraagt 401 en 403 uit te leggen).
const meldingen = {
  400: 'De invoer klopt niet. Controleer de velden.',
  401: 'Je bent niet ingelogd (401). Log in om dit te doen.',
  403: 'Je bent ingelogd, maar je rol mag dit niet (403). Alleen Editor en Admin mogen projecten en blogposts beheren.',
  404: 'Niet gevonden (404).',
}

export async function apiRequest(path, { body, ...options } = {}) {
  const request = {
    ...options,
    // Stuur de Identity-cookie mee. Het wachtwoord bewaren we NERGENS in de frontend.
    credentials: 'include',
    headers: { ...options.headers },
  }

  if (body !== undefined) {
    request.headers['Content-Type'] = 'application/json'
    request.body = JSON.stringify(body)
  }

  // CSRF-bescherming (opdracht 6): bij elke schrijfactie eerst een vers token ophalen
  // en dat meesturen in de header X-CSRF-TOKEN. De API controleert het samen met de antiforgery-cookie.
  const method = (options.method ?? 'GET').toUpperCase()
  if (method !== 'GET') {
    request.headers['X-CSRF-TOKEN'] = await haalCsrfToken()
  }

  // Alle paden beginnen met /api. Tijdens npm run dev stuurt de Vite-proxy dit door naar de API.
  const response = await fetch(`/api${path}`, request)

  if (!response.ok) {
    const details = await response.json().catch(() => null)
    throw new ApiError(maakFoutTekst(response.status, details), response.status, veldFouten(details))
  }

  // 204 No Content heeft geen body (bij PUT, DELETE en logout).
  if (response.status === 204) return null

  // Sommige succesvolle antwoorden (zoals login) hebben geen JSON-body.
  const text = await response.text()
  return text ? JSON.parse(text) : null
}

async function haalCsrfToken() {
  const response = await fetch('/api/security/csrf', { credentials: 'include', cache: 'no-store' })
  if (!response.ok) throw new ApiError('Beveiligingstoken ophalen mislukt.', response.status)
  const { token } = await response.json()
  return token
}

function maakFoutTekst(status, details) {
  // Register geeft bij een fout een lijst met teksten terug, bijv. "Passwords must have at least one digit".
  if (Array.isArray(details) && details.length > 0) return details.join(' ')
  return meldingen[status] ?? `Er ging iets mis (HTTP ${status}).`
}

// ASP.NET geeft bij 400 een "errors"-object: { "Titel": ["The Titel field is required."] }.
// We maken de namen klein (titel) zodat het formulier ze per veld kan tonen.
function veldFouten(details) {
  const result = {}
  if (details && details.errors) {
    for (const [key, messages] of Object.entries(details.errors)) {
      const veld = key.replace('$.', '').toLowerCase()
      result[veld] = messages.join(' ')
    }
  }
  return result
}

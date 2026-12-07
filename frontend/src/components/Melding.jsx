import { useLocation } from 'react-router'

// Toont de uitkomst van een vorige actie ("Project opgeslagen.").
// Die tekst geven we mee bij navigate(..., { state: { melding } }).
export default function Melding() {
  const location = useLocation()
  const melding = location.state?.melding
  if (!melding) return null
  return <p role="status" className="melding succes">{melding}</p>
}

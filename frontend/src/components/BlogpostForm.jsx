import { useState } from 'react'
import Veld from './Veld.jsx'

// Formulier voor toevoegen én wijzigen van een blogpost.
export default function BlogpostForm({ beginwaarden, onOpslaan, serverFouten, bezig }) {
  const [waarden, setWaarden] = useState({
    titel: beginwaarden?.titel ?? '',
    inhoud: beginwaarden?.inhoud ?? '',
    publicatiedatum: beginwaarden?.publicatiedatum?.slice(0, 10) ?? '',
  })
  const [fouten, setFouten] = useState({})

  function wijzig(e) {
    setWaarden({ ...waarden, [e.target.name]: e.target.value })
  }

  function controleer() {
    const f = {}
    if (!waarden.titel.trim()) f.titel = 'Vul een titel in.'
    if (!waarden.inhoud.trim()) f.inhoud = 'Vul de inhoud in.'
    if (!waarden.publicatiedatum) f.publicatiedatum = 'Kies een publicatiedatum.'
    return f
  }

  function verstuur(e) {
    e.preventDefault()
    const f = controleer()
    setFouten(f)
    if (Object.keys(f).length > 0) return
    onOpslaan(waarden)
  }

  const toon = { ...fouten, ...serverFouten }

  return (
    <form onSubmit={verstuur} noValidate>
      <Veld id="titel" label="Titel" value={waarden.titel} onChange={wijzig} fout={toon.titel} maxLength={150} />
      <Veld id="inhoud" label="Inhoud" multiline rows={8} value={waarden.inhoud} onChange={wijzig} fout={toon.inhoud} />
      <Veld id="publicatiedatum" label="Publicatiedatum" type="date" value={waarden.publicatiedatum} onChange={wijzig} fout={toon.publicatiedatum} />
      <button type="submit" disabled={bezig}>{bezig ? 'Bezig met opslaan…' : 'Opslaan'}</button>
    </form>
  )
}

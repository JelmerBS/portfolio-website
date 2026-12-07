import { useState } from 'react'
import Veld from './Veld.jsx'

// Formulier voor toevoegen én wijzigen van een project.
// beginwaarden = leeg (nieuw) of het bestaande project (wijzigen).
export default function ProjectForm({ beginwaarden, onOpslaan, serverFouten, bezig }) {
  const [waarden, setWaarden] = useState({
    titel: beginwaarden?.titel ?? '',
    beschrijving: beginwaarden?.beschrijving ?? '',
    categorie: beginwaarden?.categorie ?? '',
    gitHubUrl: beginwaarden?.gitHubUrl ?? '',
    datum: beginwaarden?.datum?.slice(0, 10) ?? '',
  })
  const [fouten, setFouten] = useState({})

  // Bij elke toetsaanslag: de waarde van dat veld bijwerken in state.
  function wijzig(e) {
    setWaarden({ ...waarden, [e.target.name]: e.target.value })
  }

  function controleer() {
    const f = {}
    if (!waarden.titel.trim()) f.titel = 'Vul een titel in.'
    if (!waarden.beschrijving.trim()) f.beschrijving = 'Vul een beschrijving in.'
    if (!waarden.categorie.trim()) f.categorie = 'Vul een categorie in.'
    if (!waarden.datum) f.datum = 'Kies een datum.'
    return f
  }

  function verstuur(e) {
    e.preventDefault()                    // geen echte pagina-herlaadactie
    const f = controleer()
    setFouten(f)
    if (Object.keys(f).length > 0) return // eerst de fouten oplossen
    onOpslaan({ ...waarden, gitHubUrl: waarden.gitHubUrl.trim() || null })
  }

  // Fouten van de API (400) gaan voor onze eigen controle.
  const toon = { ...fouten, ...serverFouten }

  return (
    <form onSubmit={verstuur} noValidate>
      <Veld id="titel" label="Titel" value={waarden.titel} onChange={wijzig} fout={toon.titel} maxLength={100} />
      <Veld id="beschrijving" label="Beschrijving" multiline rows={5} value={waarden.beschrijving} onChange={wijzig} fout={toon.beschrijving} />
      <Veld id="categorie" label="Categorie" value={waarden.categorie} onChange={wijzig} fout={toon.categorie} maxLength={50} />
      <Veld id="gitHubUrl" label="GitHub-link (optioneel)" type="url" value={waarden.gitHubUrl} onChange={wijzig} fout={toon.githuburl} />
      <Veld id="datum" label="Datum" type="date" value={waarden.datum} onChange={wijzig} fout={toon.datum} />
      <button type="submit" disabled={bezig}>{bezig ? 'Bezig met opslaan…' : 'Opslaan'}</button>
    </form>
  )
}

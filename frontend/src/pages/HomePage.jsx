import Melding from '../components/Melding.jsx'

// De WhoAmI-pagina uit mijn eerste portfolio (opdracht 1), nu als React-component.
export default function HomePage() {
  return (
    <>
      <Melding />
      <section>
        <h2>Over mij</h2>
        <img
          src="/profiel1.webp"
          alt="Profielfoto van Jelmer, in Luigi-stijl met een telefoon in de hand"
          className="profielfoto"
        />
        <p>Dit ben ik.</p>
      </section>
      <section>
        <h2>Ervaring</h2>
        <p>HBO ICT Propedeuse</p>
        <p>HAVO Informatica</p>
      </section>
    </>
  )
}

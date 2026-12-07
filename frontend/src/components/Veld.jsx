// Eén formulierveld: label + invoer + eventuele foutmelding.
// Het label is via htmlFor/id gekoppeld aan de invoer (belangrijk voor schermlezers en toetsenbord).
export default function Veld({ id, label, fout, multiline = false, ...props }) {
  const Invoer = multiline ? 'textarea' : 'input'
  return (
    <div className="veld">
      <label htmlFor={id}>{label}</label>
      <Invoer
        id={id}
        name={id}
        aria-invalid={fout ? 'true' : undefined}
        aria-describedby={fout ? `${id}-fout` : undefined}
        {...props}
      />
      {fout && <p id={`${id}-fout`} className="veldfout">{fout}</p>}
    </div>
  )
}

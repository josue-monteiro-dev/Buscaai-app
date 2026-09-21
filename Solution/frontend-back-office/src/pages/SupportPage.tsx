const queue = [
  { ticket: 'SUP-3021', subject: 'Entrega atrasada', priority: 'Alta', owner: 'Ana Costa' },
  { ticket: 'SUP-3019', subject: 'PIN invalido', priority: 'Media', owner: 'Luan Prado' },
  { ticket: 'SUP-3018', subject: 'Erro no pagamento', priority: 'Alta', owner: 'Rita Melo' },
]

export function SupportPage() {
  return (
    <section className="card requests-card">
      <div className="card-header">
        <div>
          <h2>Fila de suporte</h2>
          <p>Tickets em acompanhamento</p>
        </div>
      </div>
      <div className="table-wrap">
        <table>
          <thead>
            <tr><th>TICKET</th><th>ASSUNTO</th><th>PRIORIDADE</th><th>RESPONSAVEL</th></tr>
          </thead>
          <tbody>
            {queue.map((row) => (
              <tr key={row.ticket}>
                <td><span className="request-id">{row.ticket}</span></td>
                <td><strong>{row.subject}</strong></td>
                <td>{row.priority}</td>
                <td>{row.owner}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </section>
  )
}

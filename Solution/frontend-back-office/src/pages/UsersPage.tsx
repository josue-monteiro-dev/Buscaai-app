const users = [
  { name: 'Joao Silva', role: 'Administrador', email: 'joao@buscaai.com' },
  { name: 'Camila Rocha', role: 'Operacoes', email: 'camila@buscaai.com' },
  { name: 'Pedro Lima', role: 'Suporte', email: 'pedro@buscaai.com' },
]

export function UsersPage() {
  return (
    <section className="card requests-card">
      <div className="card-header">
        <div>
          <h2>Usuarios e perfis</h2>
          <p>Controle de acesso para o back office</p>
        </div>
      </div>
      <div className="table-wrap">
        <table>
          <thead>
            <tr><th>NOME</th><th>PERFIL</th><th>E-MAIL</th></tr>
          </thead>
          <tbody>
            {users.map((user) => (
              <tr key={user.email}>
                <td><strong>{user.name}</strong></td>
                <td>{user.role}</td>
                <td>{user.email}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </section>
  )
}

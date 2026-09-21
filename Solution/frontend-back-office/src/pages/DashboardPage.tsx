const bars = [34, 48, 42, 68, 56, 74, 64, 88, 70, 94, 76, 100, 81, 86]

export function DashboardPage() {
  return (
    <div>
      <div className="page-heading">
        <div>
          <span className="eyebrow">SEGUNDA, 14 SET 2026</span>
          <h1>Visao geral</h1>
          <p>Acompanhe a operacao do BuscaAi em tempo real.</p>
        </div>
        <div className="live-pill"><i /> Sistema operacional</div>
      </div>

      <section className="metric-grid" aria-label="Indicadores principais">
        <Metric label="Solicitacoes hoje" value="128" change="+12,8%" note="vs. ontem" color="coral" icon="↗" />
        <Metric label="Em operacao" value="24" change="+4" note="agora" color="green" icon="◉" />
        <Metric label="Tempo medio" value="38 min" change="-6,4%" note="vs. semana" color="blue" icon="◷" />
        <Metric label="Satisfacao" value="4,8" change="+0,3" note="este mes" color="gold" icon="★" />
      </section>

      <section className="content-grid">
        <article className="card chart-card">
          <div className="card-header">
            <div>
              <h2>Fluxo de solicitacoes</h2>
              <p>Volume operacional nas ultimas 24 horas</p>
            </div>
            <button className="select-button" type="button">Ultimas 24h <span>⌄</span></button>
          </div>
          <div className="chart-summary">
            <strong>128</strong>
            <span className="positive">+12,8%</span>
            <span>vs. periodo anterior</span>
          </div>
          <div className="chart">
            <div className="y-axis"><span>160</span><span>120</span><span>80</span><span>40</span><span>0</span></div>
            <div className="chart-body">
              <div className="grid-lines"><i /><i /><i /><i /><i /></div>
              <div className="bars">
                {bars.map((height, index) => <i key={index} className={index === 9 ? 'bar highlight' : 'bar'} style={{ height: `${height}%` }} />)}
              </div>
            </div>
          </div>
          <div className="x-axis"><span>00h</span><span>04h</span><span>08h</span><span>12h</span><span>16h</span><span>20h</span><span>agora</span></div>
        </article>

        <article className="card health-card">
          <div className="card-header">
            <div>
              <h2>Saude da operacao</h2>
              <p>Status dos recursos ativos</p>
            </div>
            <span className="more">•••</span>
          </div>
          <Health label="Entregadores online" value="86%" detail="142 de 165" color="coral" />
          <Health label="Drones disponiveis" value="72%" detail="18 de 25" color="blue" />
          <Health label="Estacoes operacionais" value="94%" detail="16 de 17" color="green" />
        </article>
      </section>
    </div>
  )
}

function Metric({ label, value, change, note, color, icon }: { label: string; value: string; change: string; note: string; color: string; icon: string }) {
  return <article className="metric"><div className={`metric-icon ${color}`}>{icon}</div><span className="metric-label">{label}</span><strong>{value}</strong><div><span className={`metric-change ${color}`}>{change}</span><span className="metric-note"> {note}</span></div></article>
}

function Health({ label, value, detail, color }: { label: string; value: string; detail: string; color: string }) {
  return <div className="health-row"><div className="health-label"><span>{label}</span><strong>{value}</strong></div><div className="progress"><i className={color} style={{ width: value }} /></div><span className="health-detail">{detail}</span></div>
}

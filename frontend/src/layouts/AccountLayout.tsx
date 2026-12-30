import type { ReactNode } from 'react'

export function AccountLayout({ children }: { children: ReactNode }) {
  return <main className="shell">
    <aside className="landscape">
      <div className="brand">
        <svg width="44" height="38" viewBox="0 0 44 38" aria-hidden>
          <path fill="#ad91ff" d="M0 20 11 2h33l-5 8H16L5 28z"/>
          <path fill="white" d="m7 31 11-18h19l-5 8H23l-10 16z"/>
        </svg>
        <strong>FCG</strong>
        <span>FIAP Cloud Games</span>
      </div>
      <p className="headline">Seu próximo<br />universo <em>começa aqui.</em></p>
    </aside>
    <section className="panel">
      <div className="content">{children}</div>
    </section>
  </main>
}

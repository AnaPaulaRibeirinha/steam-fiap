import { useQuery } from '@tanstack/react-query'
import { LogOut } from 'lucide-react'
import { me, type Session } from '../features/auth/api'
import { ApiError } from '../services/api'
import { useEffect } from 'react'

type Props = { session: Session; logout: (expired: boolean) => void }

export function ProfilePage({ session, logout }: Props) {
  const { data, isPending, error, refetch } = useQuery({
    queryKey: ['account', session.user.id],
    queryFn: () => me(session.accessToken),
    retry: false,
    gcTime: 0,
  })
  useEffect(() => {
    if (error instanceof ApiError && error.status === 401) logout(true)
  }, [error, logout])

  return <>
    <h1>Minha conta</h1>
    <div className="my-8 grid gap-3 break-words" aria-live="polite">
      {isPending ? 'Consultando sua conta…' : error ? <>
        <p className="error">{error.message}</p>
        <button onClick={() => refetch()}>Tentar novamente</button>
      </> : <>
        <strong className="text-xl text-white">{data.name}</strong>
        <p>{data.email}</p>
        <p>{data.role === 'Administrator' ? 'Administrador' : 'Usuário'}</p>
      </>}
    </div>
    <button className="primary" onClick={() => logout(false)}>Sair <LogOut size={18} /></button>
  </>
}

import { ArrowRight, LoaderCircle, LockKeyhole, Mail } from 'lucide-react'
import { Link, useLocation } from 'react-router-dom'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { Field } from '../components/ui/Field'
import { loginSchema, type Login } from '../features/auth/schemas'
import { login, type Session } from '../features/auth/api'

export function LoginPage({ onLogin }: { onLogin: (session: Session) => void }) {
  const location = useLocation()
  const { register, handleSubmit, setError, formState: { errors, isSubmitting } } = useForm<Login>({
    resolver: zodResolver(loginSchema), mode: 'onTouched',
  })
  const submit = handleSubmit(async data => {
    try {
      onLogin(await login(data))
    } catch (error) {
      setError('root', { message: (error as Error).message })
    }
  })

  return <>
    <h1>Boas-vindas!</h1>
    <p className="subtitle">Entre na sua conta FIAP Cloud Games.</p>
    {location.state?.registered && <p className="success" role="status">Conta criada! Entre com seu e-mail e senha.</p>}
    {location.state?.expired && <p className="error" role="status">Sua sessão expirou. Entre novamente.</p>}
    <form noValidate onSubmit={submit}>
      <Field label="E-mail" icon={Mail} type="email" autoComplete="email" placeholder="seu@email.com"
        {...register('email')} error={errors.email?.message} />
      <Field label="Senha" icon={LockKeyhole} type="password" autoComplete="current-password" placeholder="Digite sua senha"
        {...register('password')} error={errors.password?.message} />
      {errors.root && <p role="alert" className="error">{errors.root.message}</p>}
      <button className="primary" disabled={isSubmitting}>
        {isSubmitting ? <>Entrando… <LoaderCircle className="animate-spin" /></> : <>Entrar <ArrowRight size={20} /></>}
      </button>
    </form>
    <p className="switch">Ainda não tem uma conta? <Link to="/register">Criar conta</Link></p>
  </>
}

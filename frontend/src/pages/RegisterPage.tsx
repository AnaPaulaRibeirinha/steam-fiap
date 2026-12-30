import { ArrowRight, Check, Circle, LockKeyhole, Mail, UserRound } from 'lucide-react'
import { Link, useNavigate } from 'react-router-dom'
import { useForm, useWatch } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { Field } from '../components/ui/Field'
import { registerSchema, requirements, type Registration } from '../features/auth/schemas'
import { register as createAccount } from '../features/auth/api'

export function RegisterPage() {
  const navigate = useNavigate()
  const { control, register, handleSubmit, setError, formState: { errors, isSubmitting } } = useForm<Registration>({
    resolver: zodResolver(registerSchema), mode: 'onChange',
  })
  const password = useWatch({ control, name: 'password', defaultValue: '' })
  const submit = handleSubmit(async data => {
    try {
      await createAccount(data)
      navigate('/login', { replace: true, state: { registered: true } })
    } catch (error) {
      setError('root', { message: (error as Error).message })
    }
  })
  return <>
    <h1>Criar conta</h1>
    <p className="subtitle">Cadastre-se na FIAP Cloud Games.</p>
    <form noValidate onSubmit={submit} className="signup">
      <Field label="Nome completo" icon={UserRound} autoComplete="name" placeholder="Seu nome"
        {...register('name')} error={errors.name?.message} />
      <Field label="E-mail" icon={Mail} type="email" autoComplete="email" placeholder="seu@email.com"
        {...register('email')} error={errors.email?.message} />
      <Field label="Senha" icon={LockKeyhole} type="password" autoComplete="new-password" placeholder="Crie uma senha"
        {...register('password', { deps: 'confirmation' })} error={errors.password?.message} />
      <ul className="grid grid-cols-2 gap-2 text-xs">
        {requirements.map(({ label, test }) => (
          <li key={label} className={'flex items-center gap-2 ' + (test(password) ? 'success' : '')}>
            {test(password) ? <Check size={14} aria-label="Atendido" /> : <Circle size={11} aria-label="Pendente" />}
            {label}
          </li>
        ))}
      </ul>
      <Field label="Confirmar senha" icon={LockKeyhole} type="password" autoComplete="new-password" placeholder="Repita sua senha"
        {...register('confirmation')} error={errors.confirmation?.message} />
      {errors.root && <p role="alert" className="error">{errors.root.message}</p>}
      <button className="primary" disabled={isSubmitting}>
        {isSubmitting ? 'Criando conta…' : 'Criar conta'} <ArrowRight size={20} />
      </button>
    </form>
    <p className="switch">Já tem uma conta? <Link to="/login">Entrar</Link></p>
  </>
}

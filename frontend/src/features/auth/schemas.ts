import { z } from 'zod'

export const requirements = [
  { label: '8 a 128 caracteres', test: (s: string) => s.length >= 8 && s.length <= 128 },
  { label: 'Uma letra', test: (s: string) => /\p{L}/u.test(s) },
  { label: 'Um número', test: (s: string) => /\p{Nd}/u.test(s) },
  { label: 'Um símbolo', test: (s: string) => /[^\p{L}\p{Nd}]/u.test(s) },
]

export const loginSchema = z.object({
  email: z.string().trim().pipe(z.email('Informe um e-mail válido.')),
  password: z.string().min(1, 'Digite sua senha.'),
})

export const registerSchema = loginSchema.extend({
  name: z.string().trim().min(1, 'Informe seu nome.').max(120, 'Use até 120 caracteres.'),
  email: loginSchema.shape.email.refine(s => s.length <= 200, 'Use até 200 caracteres.'),
  password: z.string().refine(s => requirements.every(rule => rule.test(s)), 'Confira os requisitos da senha.'),
  confirmation: z.string().min(1, 'Confirme sua senha.'),
}).refine(data => data.password === data.confirmation, {
  path: ['confirmation'], message: 'As senhas precisam ser iguais.',
})

export type Login = z.infer<typeof loginSchema>
export type Registration = z.infer<typeof registerSchema>

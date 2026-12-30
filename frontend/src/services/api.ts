const baseUrl = (import.meta.env.VITE_API_URL || 'http://localhost:5013/api/v1').replace(/\/$/, '')

export class ApiError extends Error {
  constructor(public status: number, message: string) {
    super(message)
  }
}

export async function request<T>(path: string, options: RequestInit): Promise<T> {
  let response: Response
  try {
    response = await fetch(baseUrl + path, {
      ...options,
      signal: AbortSignal.timeout(15000),
      headers: { Accept: 'application/json, application/problem+json', ...options.headers },
    })
  } catch {
    throw new ApiError(0, 'Não foi possível conectar à plataforma. Tente novamente.')
  }

  const data = await response.json().catch(() => null)
  if (!response.ok) {
    const messages: Record<number, string> = {
      400: 'Revise os dados informados.',
      401: 'E-mail ou senha inválidos ou conta desativada.',
      409: 'Este e-mail já está cadastrado.',
      429: 'Muitas tentativas. Aguarde um pouco e tente novamente.',
    }
    throw new ApiError(response.status, messages[response.status] ?? 'Serviço indisponível. Tente novamente.')
  }
  if (!data) throw new ApiError(0, 'Resposta inesperada da plataforma.')
  return data
}

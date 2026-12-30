import assert from 'node:assert/strict'
import test from 'node:test'
import { loginSchema, registerSchema } from '../src/features/auth/schemas.ts'

const account = {
  name: ' Jogador Teste ', email: ' jogador@example.org ',
  password: 'Exemplo!1', confirmation: 'Exemplo!1',
}

test('cadastro normaliza o nome e o e-mail e descarta permissões extras', () => {
  const parsed = registerSchema.parse({ ...account, role: 'Administrator' })
  assert.equal(parsed.name, 'Jogador Teste')
  assert.equal(parsed.email, 'jogador@example.org')
  assert.equal('role' in parsed, false)
})

test('cadastro rejeita nome vazio ou acima do limite', () => {
  for (const name of [' ', 'a'.repeat(121)]) {
    assert.equal(registerSchema.safeParse({ ...account, name }).success, false)
  }
})

test('senha exige comprimento válido, letra, número e símbolo', () => {
  for (const password of ['Aa1!', 'Aa1!' + 'a'.repeat(125), '1234567!', 'ABCDEFG!', 'abcdefg1']) {
    assert.equal(registerSchema.safeParse({ ...account, password, confirmation: password }).success, false)
  }
})

test('cadastro aceita os dois limites de tamanho da senha', () => {
  for (const size of [8, 128]) {
    const password = 'A1!' + 'a'.repeat(size - 3)
    assert.ok(registerSchema.safeParse({ ...account, password, confirmation: password }).success)
  }
})

test('confirmação divergente aponta o campo correto', () => {
  const result = registerSchema.safeParse({ ...account, confirmation: 'outra' })
  assert.deepEqual(result.error?.issues[0].path, ['confirmation'])
})

test('login rejeita e-mail inválido e senha vazia', () => {
  assert.equal(loginSchema.safeParse({ ...account, email: 'invalido' }).success, false)
  assert.equal(loginSchema.safeParse({ ...account, password: '' }).success, false)
})

import { useCallback, useEffect, useState } from 'react'
import { Navigate, Route, Routes, useNavigate } from 'react-router-dom'
import { useQueryClient } from '@tanstack/react-query'
import type { Session } from './features/auth/api'
import { LoginPage } from './pages/LoginPage'
import { RegisterPage } from './pages/RegisterPage'
import { ProfilePage } from './pages/ProfilePage'
import { AccountLayout } from './layouts/AccountLayout'

export function App() {
  const [session, setSession] = useState<Session | null>(null)
  const client = useQueryClient()
  const navigate = useNavigate()
  const logout = useCallback((expired: boolean) => {
    setSession(null)
    client.clear()
    navigate('/login', { replace: true, state: { expired } })
  }, [client, navigate])

  useEffect(() => {
    if (!session) return
    const timer = window.setTimeout(() => logout(true), Date.parse(session.expiresAt) - Date.now())
    return () => window.clearTimeout(timer)
  }, [session, logout])

  return <AccountLayout>
    <Routes>
      {session ? (
        <Route path="/profile" element={<ProfilePage session={session} logout={logout} />} />
      ) : <>
        <Route path="/login" element={<LoginPage onLogin={setSession} />} />
        <Route path="/register" element={<RegisterPage />} />
      </>}
      <Route path="*" element={<Navigate replace to={session ? '/profile' : '/login'} />} />
    </Routes>
  </AccountLayout>
}

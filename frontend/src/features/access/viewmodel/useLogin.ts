import { useState } from 'react'
import type { FormEvent } from 'react'
import { useLocation } from 'react-router-dom'
import { homePath, useAuth } from '@/auth/authContext'
import { useAction } from '@/lib/hooks'

export function useLogin() {
  const { user, login } = useAuth()
  const location = useLocation()
  const state = location.state as { from?: string; activated?: boolean } | null
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const action = useAction()

  const destination = user ? state?.from ?? homePath(user) : null

  async function submit(e: FormEvent) {
    e.preventDefault()
    await action.run(() => login(email.trim(), password))
  }

  return { destination, state, email, setEmail, password, setPassword, action, submit }
}

import { useState } from 'react'
import type { FormEvent } from 'react'
import { useLocation, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import { api } from '@/api/endpoints'
import { useAction } from '@/lib/hooks'

export function useActivate() {
  const params = useParams()
  const [search] = useSearchParams()
  const navigate = useNavigate()
  const { hash } = useLocation()
  const urlToken = new URLSearchParams(hash.slice(1)).get('token') ?? params.token ?? search.get('token') ?? ''
  const [tokenInput, setTokenInput] = useState('')
  const [code, setCode] = useState('')
  const [password, setPassword] = useState('')
  const [confirm, setConfirm] = useState('')
  const action = useAction()

  const token = urlToken || tokenInput.trim()
  const lengthOk = password.length >= 12 && password.length <= 128
  const matches = password === confirm
  const canSubmit = !!token && code.trim().length > 0 && lengthOk && matches

  async function submit(e: FormEvent) {
    e.preventDefault()
    if (!canSubmit) return
    const result = await action.run(() => api.auth.activate({ token, code: code.trim(), password }))
    if (result.ok) navigate('/login', { replace: true, state: { activated: true } })
  }

  return { urlToken, tokenInput, setTokenInput, code, setCode, password, setPassword, confirm, setConfirm, lengthOk, matches, canSubmit, action, submit }
}

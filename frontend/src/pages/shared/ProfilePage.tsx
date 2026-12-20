import { Input } from '@/components/ui/input'
import { useState } from 'react'
import type { FormEvent } from 'react'
import { api } from '../../api/endpoints'
import type { Profile } from '../../api/types'
import { hasAnyRole, useAuth } from '../../auth/authContext'
import { Avatar, Button, Card, ErrorBox, Field, Loading, Notice, PageHeader } from '../../components/ui'
import { roleLabels } from '../../lib/format'
import { useAction, useQuery } from '../../lib/hooks'

const maxAvatar = 5 * 1024 * 1024

function ProfileForm({ profile, onSaved }: { profile: Profile; onSaved: () => void }) {
  const [firstName, setFirstName] = useState(profile.firstName ?? '')
  const [lastName, setLastName] = useState(profile.lastName ?? '')
  const [phone, setPhone] = useState(profile.phone ?? '')
  const [hhProfileUrl, setHhProfileUrl] = useState(profile.hhProfileUrl ?? '')
  const [saved, setSaved] = useState(false)
  const action = useAction()

  async function submit(event: FormEvent) {
    event.preventDefault()
    setSaved(false)
    const result = await action.run(() => api.me.updateProfile({
      firstName: firstName.trim(),
      lastName: lastName.trim(),
      phone: phone.trim() || null,
      hhProfileUrl: hhProfileUrl.trim() || null,
    }))
    if (result.ok) {
      setSaved(true)
      onSaved()
    }
  }

  return (
    <form className="stack" onSubmit={submit}>
      <div className="form-grid">
        <Field label="Имя">
          <Input className="input" required maxLength={120} value={firstName} onChange={(event) => setFirstName(event.target.value)} />
        </Field>
        <Field label="Фамилия">
          <Input className="input" required maxLength={120} value={lastName} onChange={(event) => setLastName(event.target.value)} />
        </Field>
      </div>
      <Field label="Email" hint="Меняется только через администратора">
        <Input className="input" value={profile.email ?? ''} disabled />
      </Field>
      <div className="form-grid">
        <Field label="Телефон">
          <Input className="input" type="tel" value={phone} onChange={(event) => setPhone(event.target.value)} />
        </Field>
        <Field label="Профиль на hh.ru">
          <Input className="input" type="url" value={hhProfileUrl} onChange={(event) => setHhProfileUrl(event.target.value)} />
        </Field>
      </div>
      {action.error && <Notice tone="error">{action.error}</Notice>}
      {saved && <Notice tone="success">Профиль сохранён</Notice>}
      <div><Button type="submit" loading={action.busy}>Сохранить</Button></div>
    </form>
  )
}

export function ProfilePage() {
  const { user } = useAuth()
  const isCandidate = hasAnyRole(user, ['Candidate'])
  const profile = useQuery(isCandidate ? 'profile:page' : null, () => api.me.profile())
  const avatar = useAction()
  const [avatarError, setAvatarError] = useState<string | null>(null)

  async function pickAvatar(file: File | undefined) {
    if (!file) return
    setAvatarError(null)
    const extension = file.name.slice(file.name.lastIndexOf('.')).toLowerCase()
    if (!['.jpg', '.jpeg', '.png'].includes(extension)) {
      setAvatarError('Подходят только JPEG и PNG')
      return
    }
    if (file.size > maxAvatar) {
      setAvatarError('Размер файла не должен превышать 5 МиБ')
      return
    }
    const result = await avatar.run(() => api.me.uploadAvatar(file))
    if (result.ok) profile.reload()
  }

  if (!isCandidate) {
    return (
      <div className="container-narrow stack-lg">
        <PageHeader title="Профиль" subtitle={user ? user.roles.map((role) => roleLabels[role]).join(', ') : undefined} />
        <Notice tone="info">Серверный API предоставляет редактирование личного профиля только для аккаунта кандидата. Для сотрудников изменение профиля пока не поддерживается API.</Notice>
      </div>
    )
  }

  return (
    <div className="container-narrow stack-lg">
      <PageHeader title="Профиль" subtitle={user ? user.roles.map((role) => roleLabels[role]).join(', ') : undefined} />
      {profile.loading && <Loading />}
      {profile.error && <ErrorBox message={profile.error} onRetry={profile.reload} />}
      {profile.data && (
        <>
          <Card title="Фото">
            <div className="row">
              <Avatar name={profile.data.fullName} fileId={profile.data.avatarFileId} isOwnProfile size={84} />
              <div className="stack-sm">
                <label className="btn btn-secondary btn-md">
                  {avatar.busy ? 'Загружаем…' : 'Загрузить фото'}
                  <input
                    type="file"
                    accept="image/jpeg,image/png"
                    hidden
                    disabled={avatar.busy}
                    onChange={(event) => {
                      void pickAvatar(event.target.files?.[0])
                      event.target.value = ''
                    }}
                  />
                </label>
                <span className="muted small">JPEG или PNG, до 5 МиБ</span>
              </div>
            </div>
            {(avatarError || avatar.error) && <Notice tone="error">{avatarError ?? avatar.error}</Notice>}
          </Card>
          <Card title="Контактные данные">
            <ProfileForm profile={profile.data} onSaved={profile.reload} />
          </Card>
        </>
      )}
    </div>
  )
}

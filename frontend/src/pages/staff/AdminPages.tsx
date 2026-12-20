import { ConfirmDialog } from '@/components/ConfirmDialog'
import { collectPages } from '@/api/pages'
import { Input } from '@/components/ui/input'
import { Table, TableHeader, TableBody, TableRow, TableHead, TableCell } from '@/components/ui/table'
import { useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useLocation } from 'react-router-dom'
import { api, asList } from '../../api/endpoints'
import type { Employee, Role } from '../../api/types'
import {
  Badge,
  Button,
  Card,
  Empty,
  ErrorBox,
  Field,
  Loading,
  Modal,
  Notice,
  PageHeader,
} from '../../components/ui'
import { roleLabels } from '../../lib/format'
import { useAction, useQuery } from '../../lib/hooks'

const tabs = [
  { to: '/app/admin/employees', label: 'Сотрудники' },
  { to: '/app/admin/departments', label: 'Подразделения' },
  { to: '/app/admin/roles', label: 'Роли и права' },
]

function AdminTabs() {
  const { pathname } = useLocation()
  return (
    <nav className="seg">
      {tabs.map((t) => (
        <Link key={t.to} to={t.to} className={pathname === t.to ? 'seg-item active' : 'seg-item'}>
          {t.label}
        </Link>
      ))}
    </nav>
  )
}

const staffRoles: Role[] = ['Admin', 'Recruiter', 'Mentor']

function RoleChecks({ value, onChange }: { value: Role[]; onChange: (roles: Role[]) => void }) {
  return (
    <div className="checks">
      {staffRoles.map((r) => (
        <label key={r} className="check">
          <input
            type="checkbox"
            checked={value.includes(r)}
            onChange={() => onChange(value.includes(r) ? value.filter((x) => x !== r) : [...value, r])}
          />
          <span>{roleLabels[r]}</span>
        </label>
      ))}
    </div>
  )
}

export function AdminDepartmentsPage() {
  const list = useQuery('departments', () => api.departments.list())
  const [name, setName] = useState('')
  const [renaming, setRenaming] = useState<{ id: string; name: string } | null>(null)
  const action = useAction()
  const items = asList(list.data)

  async function add(e: FormEvent) {
    e.preventDefault()
    if (!name.trim()) return
    const result = await action.run(() => api.departments.create(name.trim()))
    if (result.ok) {
      setName('')
      list.reload()
    }
  }

  async function rename() {
    if (!renaming || !renaming.name.trim()) return
    const result = await action.run(() => api.departments.rename(renaming.id, renaming.name.trim()))
    if (result.ok) {
      setRenaming(null)
      list.reload()
    }
  }

  return (
    <div className="stack-lg">
      <PageHeader title="Администрирование" />
      <AdminTabs />
      <Card title="Подразделения">
        <div className="stack">
          <form className="row" onSubmit={add}>
            <Input className="input grow" placeholder="Название подразделения" value={name} onChange={(e) => setName(e.target.value)} />
            <Button type="submit" loading={action.busy && !renaming}>
              Добавить
            </Button>
          </form>
          {action.error && !renaming && <Notice tone="error">{action.error}</Notice>}
          {list.loading && <Loading />}
          {list.error && <ErrorBox message={list.error} onRetry={list.reload} />}
          {!list.loading && items.length === 0 && <Empty title="Подразделений пока нет" />}
          <ul className="doc-list">
            {items.map((d) => (
              <li key={d.id} className="doc-item">
                <span className="strong">
                  {d.name}
                </span>
                <Button variant="secondary" size="sm" onClick={() => setRenaming({ id: d.id, name: d.name })}>
                  Переименовать
                </Button>
              </li>
            ))}
          </ul>
        </div>
      </Card>
      {renaming && (
        <Modal busy={action.busy}
          title="Переименование"
          onClose={() => setRenaming(null)}
          footer={
            <>
              <Button variant="ghost" onClick={() => setRenaming(null)}>
                Отмена
              </Button>
              <Button onClick={rename} loading={action.busy}>
                Сохранить
              </Button>
            </>
          }
        >
          <div className="stack">
            <Field label="Название">
              <Input className="input" value={renaming.name} onChange={(e) => setRenaming({ ...renaming, name: e.target.value })} />
            </Field>
            {action.error && <Notice tone="error">{action.error}</Notice>}
          </div>
        </Modal>
      )}
    </div>
  )
}

function EmployeeCreateModal({ onClose, onCreated }: { onClose: () => void; onCreated: () => void }) {
  const departments = useQuery('departments', () => api.departments.list())
  const [firstName, setFirstName] = useState('')
  const [lastName, setLastName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [phone, setPhone] = useState('')
  const [departmentId, setDepartmentId] = useState('')
  const [roles, setRoles] = useState<Role[]>(['Recruiter'])
  const action = useAction()

  async function submit(e: FormEvent) {
    e.preventDefault()
    const result = await action.run(() => api.employees.create({
      email: email.trim(),
      password,
      firstName: firstName.trim(),
      lastName: lastName.trim(),
      phone: phone.trim() || null,
      roles,
      departmentId,
    }))
    if (result.ok) onCreated()
  }

  return (
    <Modal busy={action.busy} title="Новый сотрудник" onClose={onClose} wide>
      <form className="stack" onSubmit={submit}>
        <div className="form-grid">
          <Field label="Имя">
            <Input className="input" required maxLength={120} value={firstName} onChange={(e) => setFirstName(e.target.value)} />
          </Field>
          <Field label="Фамилия">
            <Input className="input" required maxLength={120} value={lastName} onChange={(e) => setLastName(e.target.value)} />
          </Field>
          <Field label="Email">
            <Input className="input" type="email" required value={email} onChange={(e) => setEmail(e.target.value)} />
          </Field>
          <Field label="Временный пароль" hint="Не менее 12 символов.">
            <Input className="input" type="password" required minLength={12} autoComplete="new-password" value={password} onChange={(e) => setPassword(e.target.value)} />
          </Field>
          <Field label="Телефон">
            <Input className="input" type="tel" value={phone} onChange={(e) => setPhone(e.target.value)} />
          </Field>
          <Field label="Подразделение">
            <select className="select" required value={departmentId} onChange={(e) => setDepartmentId(e.target.value)}>
              <option value="">Выберите подразделение</option>
              {asList(departments.data).map((d) => <option key={d.id} value={d.id}>{d.name}</option>)}
            </select>
          </Field>
        </div>
        <Field label="Роли">
          <RoleChecks value={roles} onChange={setRoles} />
        </Field>
        {action.error && <Notice tone="error">{action.error}</Notice>}
        <div className="row">
          <Button type="submit" loading={action.busy} disabled={roles.length === 0 || !departmentId}>Создать</Button>
          <Button variant="ghost" onClick={onClose}>Отмена</Button>
        </div>
      </form>
    </Modal>
  )
}

function EmployeeRolesModal({ employee, onClose, onSaved }: { employee: Employee; onClose: () => void; onSaved: () => void }) {
  const [roles, setRoles] = useState<Role[]>(employee.roles.filter((r) => r !== 'Candidate'))
  const action = useAction()

  async function save() {
    const nextRoles = [...employee.roles.filter((role) => role === 'Candidate'), ...roles]
    const result = await action.run(() => api.employees.update(employee.id, {
      firstName: employee.firstName,
      lastName: employee.lastName,
      phone: employee.phone ?? null,
      departmentId: employee.departmentId,
      roles: nextRoles,
    }))
    if (result.ok) onSaved()
  }

  return (
    <Modal busy={action.busy}
      title={`Роли: ${employee.fullName}`}
      onClose={onClose}
      footer={
        <>
          <Button variant="ghost" onClick={onClose}>Отмена</Button>
          <Button onClick={save} loading={action.busy} disabled={roles.length === 0}>Сохранить</Button>
        </>
      }
    >
      <div className="stack">
        <RoleChecks value={roles} onChange={setRoles} />
        {action.error && <Notice tone="error">{action.error}</Notice>}
      </div>
    </Modal>
  )
}

export function AdminEmployeesPage() {
  const list = useQuery('employees:all', signal => collectPages(api.employees.list, signal))
  const departments = useQuery('departments', () => api.departments.list())
  const [creating, setCreating] = useState(false)
  const [editing, setEditing] = useState<Employee | null>(null)
  const [target, setTarget] = useState<Employee | null>(null)
  const action = useAction()
  const departmentNames = new Map(asList(departments.data).map((department) => [department.id, department.name]))
  const items = asList(list.data).map((employee) => ({ ...employee, departmentName: departmentNames.get(employee.departmentId) ?? null }))

  async function toggleBlock(e: Employee) {
    const result = await action.run(() => (e.isBlocked ? api.employees.unblock(e.id) : api.employees.block(e.id)))
    if (result.ok) {
      setTarget(null)
      list.reload()
    }
  }

  return (
    <div className="stack-lg">
      <PageHeader title="Администрирование" actions={<Button onClick={() => setCreating(true)}>Новый сотрудник</Button>} />
      <AdminTabs />
      {target && (
        <ConfirmDialog
          title={target.isBlocked ? 'Разблокировать сотрудника?' : 'Заблокировать сотрудника?'}
          description={`${target.fullName} · ${target.email}`}
          confirmLabel={target.isBlocked ? 'Разблокировать' : 'Заблокировать'}
          danger={!target.isBlocked}
          busy={action.busy}
          error={action.error}
          onClose={() => setTarget(null)}
          onConfirm={() => void toggleBlock(target)}
        />
      )}
      {list.loading && <Loading />}
      {list.error && <ErrorBox message={list.error} onRetry={list.reload} />}
      {!list.loading && !list.error && items.length === 0 && <Empty title="Сотрудников пока нет" />}
      {items.length > 0 && <p className="muted small">Всего сотрудников — {items.length}</p>}
      {items.length > 0 && (
        <div className="table-wrap card">
          <Table className="table">
            <TableHeader>
              <TableRow>
                <TableHead>Сотрудник</TableHead>
                <TableHead>Роли</TableHead>
                <TableHead>Подразделение</TableHead>
                <TableHead>Статус</TableHead>
                <TableHead />
              </TableRow>
            </TableHeader>
            <TableBody>
              {items.map((e) => (
                <TableRow key={e.id}>
                  <TableCell>
                    <div className="strong">{e.fullName}</div>
                    <div className="muted small">{e.email}</div>
                  </TableCell>
                  <TableCell>
                    <div className="row wrap">
                      {e.roles.map((r) => (
                        <Badge key={r} tone="blue">
                          {roleLabels[r]}
                        </Badge>
                      ))}
                    </div>
                  </TableCell>
                  <TableCell>{e.departmentName ?? '—'}</TableCell>
                  <TableCell>{e.isBlocked ? <Badge tone="red">Заблокирован</Badge> : <Badge tone="green">Активен</Badge>}</TableCell>
                  <TableCell>
                    <div className="row">
                      <Button variant="secondary" size="sm" onClick={() => setEditing(e)}>
                        Роли
                      </Button>
                      <Button variant={e.isBlocked ? 'soft' : 'ghost'} size="sm" onClick={() => { action.setError(null); setTarget(e) }} disabled={action.busy}>
                        {e.isBlocked ? 'Разблокировать' : 'Заблокировать'}
                      </Button>
                    </div>
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </div>
      )}
      {creating && (
        <EmployeeCreateModal
          onClose={() => setCreating(false)}
          onCreated={() => {
            setCreating(false)
            list.reload()
          }}
        />
      )}
      {editing && (
        <EmployeeRolesModal
          employee={editing}
          onClose={() => setEditing(null)}
          onSaved={() => {
            setEditing(null)
            list.reload()
          }}
        />
      )}
    </div>
  )
}

function PermissionToggle({
  roleCode,
  permissionCode,
  checked,
  allowed,
  onChange,
  disabled,
}: {
  roleCode: string
  permissionCode: string
  checked: boolean
  allowed: boolean
  onChange: (checked: boolean) => void
  disabled: boolean
}) {
  if (!allowed) return <span className="muted">—</span>
  return (
    <input
      type="checkbox"
      aria-label={`${permissionCode}: ${roleLabels[roleCode as Role] ?? roleCode}`}
      checked={checked}
      disabled={disabled}
      onChange={(event) => onChange(event.target.checked)}
    />
  )
}

export function AdminRolesPage() {
  const catalog = useQuery('roles:catalog', () => api.roles.catalog())
  const action = useAction()
  const roles = catalog.data?.roles ?? []
  const permissions = catalog.data?.permissions ?? []

  async function toggle(roleCode: string, permissionCode: string, enabled: boolean) {
    const result = await action.run(() => enabled
      ? api.roles.grant(roleCode, permissionCode)
      : api.roles.revoke(roleCode, permissionCode))
    if (result.ok) catalog.reload()
  }

  return (
    <div className="stack-lg">
      <PageHeader title="Администрирование" />
      <AdminTabs />
      <Notice tone="info">
        Здесь отображаются разрешения из серверного каталога. Изменения применяются на сервере; окончательная проверка доступа всегда выполняется API.
      </Notice>
      {catalog.loading && <Loading />}
      {catalog.error && <ErrorBox message={catalog.error} onRetry={catalog.reload} />}
      {action.error && <Notice tone="error">{action.error}</Notice>}
      {!catalog.loading && !catalog.error && permissions.length === 0 && <Empty title="Каталог разрешений пуст" />}
      {permissions.length > 0 && (
        <div className="table-wrap card">
          <Table className="table">
            <TableHeader>
              <TableRow>
                <TableHead>Разрешение</TableHead>
                {roles.map((role) => <TableHead key={role.code}>{roleLabels[role.code as Role] ?? role.code}</TableHead>)}
              </TableRow>
            </TableHeader>
            <TableBody>
              {permissions.map((permission) => (
                <TableRow key={permission.code}>
                  <TableCell>
                    <div className="strong">{permission.description || permission.code}</div>
                    <div className="muted small">{permission.code}</div>
                  </TableCell>
                  {roles.map((role) => (
                    <TableCell key={role.code}>
                      <PermissionToggle
                        roleCode={role.code}
                        permissionCode={permission.code}
                        checked={role.permissions.includes(permission.code)}
                        allowed={permission.eligibleRoles.includes(role.code)}
                        disabled={action.busy}
                        onChange={(checked) => void toggle(role.code, permission.code, checked)}
                      />
                    </TableCell>
                  ))}
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </div>
      )}
    </div>
  )
}

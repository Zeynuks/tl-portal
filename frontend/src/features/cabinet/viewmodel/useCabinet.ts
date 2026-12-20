import { useState } from 'react'
import { api } from '@/api/endpoints'
import { useQuery } from '@/lib/hooks'

export function useCabinet() {
  const [selectedId, select] = useState<string>()
  const list = useQuery('me:applications', api.me.applications)
  const items = list.data ?? []
  const active = items.find(item => item.id === selectedId) ?? items[0]
  const detail = useQuery(active ? `me:application:${active.id}` : null, () => api.me.application(active.id))
  return { list, items, active, select, detail }
}

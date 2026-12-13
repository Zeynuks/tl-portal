import { Notice, PageHeader } from '../../components/ui'

export default function ReportsPage() {
  return (
    <div className="stack-lg">
      <PageHeader title="Отчёты" subtitle="Аналитика по подбору и работе команды" />
      <Notice tone="info">
        В текущем API бэкенда нет методов для получения отчётов. Страница оставлена как информационная точка входа; она не отправляет фиктивные запросы и не показывает неподтверждённые данные.
      </Notice>
      <p className="muted">
        После появления серверных методов аналитики этот экран можно подключить к реальным данным без изменения существующих API-контрактов.
      </p>
    </div>
  )
}

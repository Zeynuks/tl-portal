# TL Portal — frontend

Клиент внутренней системы найма. Используемый стек: React 19, TypeScript, Vite, React Router, SignalR, Tailwind CSS и shadcn/ui (Radix).

## Запуск

```bash
cd frontend
npm ci
npm run dev
```

Для запуска через Docker Compose из корня репозитория:

```bash
docker compose up --build
```

Откройте [TL Portal](http://localhost:5173/). В Docker Vite проксирует `/api` и `/hubs` на `http://portalapi:8080`, при запуске на хосте — на `http://localhost:8080`. Для другого адреса API задайте `VITE_PROXY_TARGET` в окружении frontend.

## Проверки

```bash
npm run lint
npm run build
```

Тесты чистых функций запускаются встроенным `node:test` и не требуют отдельной тестовой библиотеки. Для проекта требуется версия Node.js, поддерживающая `--experimental-strip-types` (Node.js 22.12+).

## Интерфейс и данные

Макеты Stitch находятся в `docs/stitch_tl_portal_pt1` и `docs/stitch_tl_portal_pt2`. Токены темы определены в `src/index.css`, общие стили — в `src/styles.css`. Компоненты shadcn/ui находятся в `src/components/ui/`, проектные обёртки — в `src/components/ui.tsx`.

Модули `src/features/access`, `cabinet` и `directories` содержат хуки ViewModel. Фильтры списков находятся в `directories/model`. Страницы используют клиент `src/api/endpoints.ts`. При изменении API проверьте параметры запросов в контроллерах PortalApi.

Для вакансий сервер выполняет поиск, фильтрацию и пагинацию. Для поиска по имени кандидата и фильтрации откликов по исходу клиент читает все доступные страницы порциями по 100 записей. С увеличением каталога стоит перенести эти фильтры на сервер. Справочники сотрудников и подразделений на странице вакансий запрашиваются только для администратора.

# TL Portal — frontend

Клиент внутренней системы найма. Используемый стек: React 19, TypeScript, Vite, React Router и SignalR.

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

Vite проксирует `/api` и `/hubs` на `http://localhost:8080` по умолчанию. Для другого адреса API задайте `VITE_PROXY_TARGET` в окружении frontend.

## Проверки

```bash
npm test
npm run lint
npm run build
```

Тесты чистых функций запускаются встроенным `node:test` и не требуют отдельной тестовой библиотеки. Для проекта требуется версия Node.js, поддерживающая `--experimental-strip-types` (Node.js 22.12+).

Подход к разделению Model / ViewModel / View, диалогам, API-границе и тестированию описан в [ARCHITECTURE.md](./ARCHITECTURE.md).

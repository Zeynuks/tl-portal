FROM node:24-alpine

WORKDIR /app

ENV VITE_PROXY_TARGET=http://portalapi:8080

EXPOSE 5173

CMD ["sh", "-c", "npm ci --include=dev --no-audit --no-fund && exec npm run dev -- --host 0.0.0.0 --port 5173 --strictPort"]

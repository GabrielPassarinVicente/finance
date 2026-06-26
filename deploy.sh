#!/bin/bash
set -e

echo "🚀 Iniciando deploy do FinanceFlow..."

git pull origin main

if [ ! -f .env ]; then
  cp .env.example .env
  echo "⚠️  Arquivo .env criado a partir do .env.example. Edite as variáveis antes de usar em produção!"
fi

docker compose down

docker compose build --no-cache

docker compose up -d

echo "✅ Deploy concluído! Acesse http://localhost"

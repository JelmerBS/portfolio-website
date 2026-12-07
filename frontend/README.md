# Frontend (React + Vite)

Zie de [README in de hoofdmap](../README.md) voor starten, de Vite-proxy, cookies/CSRF en Docker.

Mappen in `src/`:
- `api/` – alle aanroepen naar de API (`client.js` doet de fetch, cookie en CSRF-token)
- `auth/` – wie is er ingelogd (`AuthProvider`, `useAuth`)
- `components/` – herbruikbare onderdelen (kaarten, formulieren, layout, meldingen)
- `pages/` – één component per pagina/route

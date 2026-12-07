import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { BrowserRouter } from 'react-router'
import './index.css'
import App from './App.jsx'

// Startpunt van de app: React tekent <App /> in <div id="root"> uit index.html.
// BrowserRouter laat React Router de URL in de adresbalk volgen (/projects, /blog/3, ...).
createRoot(document.getElementById('root')).render(
  <StrictMode>
    <BrowserRouter>
      <App />
    </BrowserRouter>
  </StrictMode>,
)

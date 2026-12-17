import React from 'react';
import ReactDOM from 'react-dom/client';
import { BrowserRouter } from 'react-router-dom';

// Bootstrap 5.3.9: CSS first, then the theme stylesheet (added by ThemeContext) so theme rules win.
import 'bootstrap/dist/css/bootstrap.min.css';
import '@fortawesome/fontawesome-free/css/all.min.css';

// Bootstrap 5.3.9 JS (navbar/dropdown/collapse primitives). Popper is its explicit positioning dependency.
import '@popperjs/core';
import 'bootstrap/dist/js/bootstrap.esm.min.js';

import App from './App.jsx';
import { ThemeProvider } from './context/ThemeContext.jsx';

ReactDOM.createRoot(document.getElementById('root')).render(
  <React.StrictMode>
    <BrowserRouter>
      <ThemeProvider>
        <App />
      </ThemeProvider>
    </BrowserRouter>
  </React.StrictMode>
);

import { useCallback, useEffect, useMemo, useState } from 'react';
import { ThemeContext, THEME_COUNT } from './themeStore.js';

const DARK_KEY = 'devcard:dark-mode';
const THEME_KEY = 'devcard:theme';
const DEFAULT_THEME = 1;

function readDarkMode() {
  try {
    return localStorage.getItem(DARK_KEY) === 'true';
  } catch {
    return false;
  }
}

function readTheme() {
  try {
    const n = Number(localStorage.getItem(THEME_KEY));
    return Number.isInteger(n) && n >= 1 && n <= THEME_COUNT ? n : DEFAULT_THEME;
  } catch {
    return DEFAULT_THEME;
  }
}

// Dark mode and the colour theme (theme-1.css … theme-10.css), saved in localStorage.
export function ThemeProvider({ children }) {
  const [darkMode, setDarkMode] = useState(readDarkMode);
  const [theme, setThemeState] = useState(readTheme);

  useEffect(() => {
    document.body.classList.toggle('dark-mode', darkMode);
    try {
      localStorage.setItem(DARK_KEY, String(darkMode));
    } catch {
      /* storage unavailable: keep working in memory */
    }
  }, [darkMode]);

  useEffect(() => {
    let link = document.getElementById('theme-style');
    if (!link) {
      link = document.createElement('link');
      link.id = 'theme-style';
      link.rel = 'stylesheet';
      document.head.appendChild(link);
    }
    link.href = `/assets/css/theme-${theme}.css`;
    try {
      localStorage.setItem(THEME_KEY, String(theme));
    } catch {
      /* ignore */
    }
  }, [theme]);

  const toggleDarkMode = useCallback((value) => setDarkMode(Boolean(value)), []);
  const setTheme = useCallback((n) => setThemeState(n), []);

  const value = useMemo(
    () => ({ darkMode, toggleDarkMode, theme, setTheme, themeCount: THEME_COUNT }),
    [darkMode, toggleDarkMode, theme, setTheme]
  );

  return <ThemeContext.Provider value={value}>{children}</ThemeContext.Provider>;
}

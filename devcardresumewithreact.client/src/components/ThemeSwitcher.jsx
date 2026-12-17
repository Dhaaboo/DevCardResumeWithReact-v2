import { useState } from 'react';
import { useTheme } from '../context/themeStore.js';

// "Choose Colour" panel, matching the original template: it slides in/out with the
// config-panel-open / config-panel-hide classes, and the swatches swap theme-1.css … theme-10.css.
export default function ThemeSwitcher() {
  const [open, setOpen] = useState(false);
  const { theme, setTheme, themeCount } = useTheme();
  const options = Array.from({ length: themeCount }, (_, i) => i + 1);

  const panelState = open ? 'config-panel-open' : 'config-panel-hide';

  return (
    <div id="config-panel" className={`config-panel ${panelState} d-none d-lg-block`}>
      <div className="panel-inner">
        <a
          id="config-trigger"
          className="config-trigger text-center"
          href="#"
          aria-expanded={open}
          aria-label="Open colour panel"
          onClick={(e) => {
            e.preventDefault();
            setOpen((o) => !o);
          }}
        >
          {/* data-fa-transform="down-6" from the template, expressed as CSS */}
          <i className="fas fa-cog mx-auto" style={{ transform: 'translateY(0.375em)' }} />
        </a>

        <h5 className="panel-title">Choose Colour</h5>

        <ul id="color-options" className="list-inline mb-0">
          {options.map((n) => (
            <li key={n} className={`theme-${n} list-inline-item${n === theme ? ' active' : ''}`}>
              <a
                href="#"
                aria-label={`Colour theme ${n}`}
                onClick={(e) => {
                  e.preventDefault();
                  setTheme(n);
                }}
              />
            </li>
          ))}
        </ul>

        <a
          id="config-close"
          className="close"
          href="#"
          aria-label="Close colour panel"
          onClick={(e) => {
            e.preventDefault();
            setOpen(false);
          }}
        >
          <i className="fa fa-times-circle" />
        </a>
      </div>
    </div>
  );
}

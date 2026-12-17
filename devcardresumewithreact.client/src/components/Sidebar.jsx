import { useState } from 'react';
import { Link, NavLink } from 'react-router-dom';
import DarkModeToggle from './DarkModeToggle.jsx';
import LoadState from './LoadState.jsx';
import useApi from '../hooks/useApi.js';
import { api } from '../services/api.js';
import { navItems, moreItems } from '../config/ui.js';

export default function Sidebar() {
  const [menuOpen, setMenuOpen] = useState(false);
  const [moreOpen, setMoreOpen] = useState(false);
  const { data: profile, loading, error } = useApi(api.profile);

  const closeMenu = () => {
    setMenuOpen(false);
    setMoreOpen(false);
  };

  return (
    <header className="header text-center">
      <div className="force-overflow">
        <h1 className="blog-name pt-lg-4 mb-0">
          <Link className="no-text-decoration" to="/" onClick={closeMenu}>
            {profile?.name ?? ''}
          </Link>
        </h1>

        <nav className="navbar navbar-expand-lg navbar-dark">
          <button
            className="navbar-toggler"
            type="button"
            aria-controls="navigation"
            aria-expanded={menuOpen}
            aria-label="Toggle navigation"
            onClick={() => setMenuOpen((open) => !open)}
          >
            <span className="navbar-toggler-icon" />
          </button>

          {/* No data-bs-* attributes: React owns this state, so Bootstrap JS must not also toggle it. */}
          <div id="navigation" className={`collapse navbar-collapse flex-column${menuOpen ? ' show' : ''}`}>
            <LoadState loading={loading} error={error}>
              {profile && (
                <>
                  <div className="profile-section pt-3 pt-lg-0">
                    <img className="profile-image mb-3 rounded-circle mx-auto" src={profile.photo} alt={profile.name} />
                    <div className="bio mb-3">{profile.bio}</div>

                    <ul className="social-list list-inline py-2 mx-auto">
                      {profile.socials.map((s) => (
                        <li className="list-inline-item" key={s.label}>
                          <a href={s.href} aria-label={s.label}>
                            <i className={`${s.icon} fa-fw`} />
                          </a>
                        </li>
                      ))}
                    </ul>
                    <hr />
                  </div>
                </>
              )}
            </LoadState>

            <ul className="navbar-nav flex-column text-start">
              {navItems.map((item) => (
                <li className="nav-item" key={item.to}>
                  <NavLink className="nav-link" to={item.to} end={item.end} onClick={closeMenu}>
                    <i className={`${item.icon} fa-fw me-2`} />
                    {item.label}
                  </NavLink>
                </li>
              ))}

              <li className="nav-item dropdown">
                <button
                  type="button"
                  className="nav-link dropdown-toggle btn btn-link text-start p-0"
                  aria-expanded={moreOpen}
                  onClick={() => setMoreOpen((open) => !open)}
                >
                  <i className="fas fa-cogs fa-fw me-2" />
                  More Pages
                </button>
                {moreOpen && (
                  <ul className="dropdown-menu show position-static">
                    {moreItems.map((item) => (
                      <li key={item.to}>
                        <Link className="dropdown-item" to={item.to} onClick={closeMenu}>
                          {item.label}
                        </Link>
                      </li>
                    ))}
                  </ul>
                )}
              </li>
            </ul>

            <div className="my-2">
              <Link className="btn btn-primary" to="/contact" onClick={closeMenu}>
                <i className="fas fa-paper-plane me-2" />
                Hire Me
              </Link>
            </div>

            <DarkModeToggle />
          </div>
        </nav>
      </div>
    </header>
  );
}

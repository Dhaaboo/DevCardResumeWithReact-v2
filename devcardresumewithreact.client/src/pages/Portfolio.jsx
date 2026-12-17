import { useMemo, useState } from 'react';
import PageHeader from '../components/PageHeader.jsx';
import ProjectCard from '../components/ProjectCard.jsx';
import LoadState from '../components/LoadState.jsx';
import useApi from '../hooks/useApi.js';
import { api } from '../services/api.js';
import { portfolioFilters } from '../config/ui.js';

// Replaces Isotope: filtering is plain React state over the projects fetched from the API.
export default function Portfolio() {
  const [active, setActive] = useState('*');
  const { data: projects, loading, error } = useApi(api.projects);

  const visible = useMemo(() => {
    if (!projects) return [];
    return active === '*' ? projects : projects.filter((p) => p.categories.includes(active));
  }, [projects, active]);

  return (
    <section className="portfolio-section p-3 p-lg-5">
      <div className="container">
        <PageHeader title="Portfolio" intro="A selection of recent projects I have built for clients." />

        <ul className="filters mb-5 mx-auto ps-0" role="tablist">
          {portfolioFilters.map((f) => (
            <li
              key={f.key}
              role="tab"
              tabIndex={0}
              aria-selected={active === f.key}
              className={`type mb-3 mb-lg-0${active === f.key ? ' active' : ''}`}
              onClick={() => setActive(f.key)}
              onKeyDown={(e) => {
                if (e.key === 'Enter' || e.key === ' ') setActive(f.key);
              }}
            >
              {f.label}
            </li>
          ))}
        </ul>

        <LoadState loading={loading} error={error}>
          <div className="row">
            {visible.map((project) => (
              <div className="col-md-6 mb-5" key={project.slug}>
                <ProjectCard project={project} />
              </div>
            ))}
          </div>
          {visible.length === 0 && <p className="text-center text-muted">No projects in this category yet.</p>}
        </LoadState>
      </div>
    </section>
  );
}

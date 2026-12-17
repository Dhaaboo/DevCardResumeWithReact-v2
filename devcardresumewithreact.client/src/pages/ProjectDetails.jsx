import { Link, useParams } from 'react-router-dom';
import LoadState from '../components/LoadState.jsx';
import NotFound from './NotFound.jsx';
import useApi from '../hooks/useApi.js';
import { api } from '../services/api.js';

export default function ProjectDetails() {
  const { slug } = useParams();
  const { data: project, loading, error } = useApi(() => api.project(slug), [slug]);

  if (error?.status === 404) return <NotFound />;

  return (
    <LoadState loading={loading} error={error}>
      {project && <ProjectBody project={project} />}
    </LoadState>
  );
}

function ProjectBody({ project }) {
  const cs = project.caseStudy;

  return (
    <article className="project-details p-3 p-lg-5">
      <div className="container">
        <Link to="/portfolio" className="text-link d-inline-block mb-4">
          <i className="fas fa-arrow-left me-2" />
          Back to portfolio
        </Link>

        <header className="mb-5">
          <h2 className="section-title font-weight-bold mb-2">Case Study: Project Name</h2>
          <div className="section-intro">{cs.summary}</div>
          <div className="mt-3">
            <small className="text-muted">
              Website:{' '}
              <a className="text-link" href={`https://${project.website}`} target="_blank" rel="noreferrer">
                {project.website}
              </a>
            </small>
          </div>
        </header>

        <div className="row">
          <div className="col-lg-4 mb-5">
            <img src={project.image} className="img-fluid rounded mb-4" alt={project.title} />
            <h3 className="client-name font-weight-bold mb-3">Client: {project.client}</h3>
            <p>{cs.clientDescription}</p>
            <h4 className="subheading mb-3">Project Requirements</h4>
            <ul className="requirements ps-3">
              {cs.requirements.map((r) => (
                <li key={r} className="mb-2">{r}</li>
              ))}
            </ul>
          </div>

          <div className="col-lg-8">
            <h3 className="project-section-title mb-3">Project Overview</h3>
            <p>{cs.summary}</p>

            <h3 className="project-section-title mb-3">The Challenge</h3>
            <p>{cs.challenge}</p>

            <h3 className="project-section-title mb-3">The Approach &amp; Solution</h3>
            <p>{cs.approach}</p>

            <h3 className="project-section-title mb-3">The Results</h3>
            <div className="metrics row mb-4">
              {cs.results.map((m) => (
                <div className="metric col-6 col-xl-3 mb-3" key={m.name}>
                  <div className="metric-name">{m.name}</div>
                  <div className="metric-data mb-2">
                    {m.value} {m.unit && <span className="unit">{m.unit}</span>}
                  </div>
                  <div className="metric-desc">{m.description}</div>
                </div>
              ))}
            </div>

            <blockquote className="quote-content my-4">{cs.testimonial.quote}</blockquote>
            <div className="d-flex align-items-center gap-3 mb-5">
              <img src={cs.testimonial.image} alt={cs.testimonial.name} className="rounded-circle" width="56" />
              <div>
                <div className="fw-bold">{cs.testimonial.name}</div>
                <small className="text-muted">{cs.testimonial.role}</small>
              </div>
            </div>

            <div className="cta-box p-4 rounded theme-bg-light">
              <h4 className="mb-2">Want me to help with your project?</h4>
              <p className="mb-3">
                If you take on freelance work, use this section to invite potential clients to get in touch.
              </p>
              <Link to="/contact" className="btn btn-primary">
                <i className="fas fa-paper-plane me-2" />
                Hire Me
              </Link>
            </div>
          </div>
        </div>
      </div>
    </article>
  );
}

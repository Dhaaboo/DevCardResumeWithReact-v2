import { Link } from 'react-router-dom';

export default function ProjectCard({ project }) {
  const href = `/project/${project.slug}`;

  return (
    <div className="card project-card">
      <div className="row g-0">
        <div className="col-12 col-xl-5 card-img-holder">
          <img src={project.image} className="card-img" alt={project.title} />
        </div>
        <div className="col-12 col-xl-7">
          <div className="card-body">
            <h5 className="card-title">
              <Link to={href} className="theme-link">{project.title}</Link>
            </h5>
            <p className="card-text">{project.intro}</p>
            <p className="card-text">
              <small className="text-muted">Client: {project.client}</small>
            </p>
          </div>
        </div>
      </div>
      <div className="link-mask">
        <Link className="link-mask-link" to={href} aria-label={`View ${project.title}`} />
        <div className="link-mask-text">
          <Link className="btn btn-secondary" to={href}>
            <i className="fas fa-eye me-2" />
            View Case Study
          </Link>
        </div>
      </div>
    </div>
  );
}

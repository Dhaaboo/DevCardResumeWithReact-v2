import { Link } from 'react-router-dom';
import ProjectCard from './ProjectCard.jsx';
import LoadState from './LoadState.jsx';
import useApi from '../hooks/useApi.js';
import { api } from '../services/api.js';

// Shows the first four projects, matching the homepage template.
export default function FeaturedProjects() {
  const { data: projects, loading, error } = useApi(api.projects);

  return (
    <section className="featured-section p-3 p-lg-5">
      <div className="container">
        <h2 className="section-title font-weight-bold mb-5">Featured Projects</h2>
        <LoadState loading={loading} error={error}>
          {projects && (
            <div className="row">
              {projects.slice(0, 4).map((project) => (
                <div className="col-md-6 mb-5" key={project.slug}>
                  <ProjectCard project={project} />
                </div>
              ))}
            </div>
          )}
        </LoadState>
        <div className="text-center py-3">
          <Link to="/portfolio" className="btn btn-primary">
            <i className="fas fa-arrow-alt-circle-right me-2" />
            View Portfolio
          </Link>
        </div>
      </div>
    </section>
  );
}

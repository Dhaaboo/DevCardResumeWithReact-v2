import { Link } from 'react-router-dom';
import LoadState from './LoadState.jsx';
import useApi from '../hooks/useApi.js';
import { api } from '../services/api.js';

export default function AboutTeaser() {
  const { data: profile, loading, error } = useApi(api.profile);

  return (
    <LoadState loading={loading} error={error}>
      {profile && (
        <section className="about-me-section p-3 p-lg-5 theme-bg-light">
          <div className="container">
            <div className="profile-teaser row">
              <div className="col">
                <h2 className="name font-weight-bold mb-1">{profile.name}</h2>
                <div className="tagline mb-3">{profile.title}</div>
                <div className="bio mb-4">
                  I'm a software engineer specialised in frontend and backend development for complex scalable web
                  apps. I write about software development on <Link className="text-link" to="/blog">my blog</Link>.
                  Want to know how I may help your project? Check out my project{' '}
                  <Link className="text-link" to="/portfolio">portfolio</Link> and{' '}
                  <Link className="text-link" to="/resume">online resume</Link>.
                </div>
                <div className="mb-4">
                  <Link className="btn btn-primary me-2 mb-3" to="/portfolio">
                    <i className="fas fa-arrow-alt-circle-right me-2" />
                    <span className="d-none d-md-inline">View</span> Portfolio
                  </Link>
                  <Link className="btn btn-secondary mb-3" to="/resume">
                    <i className="fas fa-file-alt me-2" />
                    <span className="d-none d-md-inline">View</span> Resume
                  </Link>
                </div>
              </div>
              <div className="col-md-5 col-lg-5">
                <img className="profile-image img-fluid mb-3 mb-lg-0 me-md-0" src={profile.photoLarge} alt={profile.name} />
              </div>
            </div>
          </div>
        </section>
      )}
    </LoadState>
  );
}

import { Link } from 'react-router-dom';
import LoadState from './LoadState.jsx';
import useApi from '../hooks/useApi.js';
import { api } from '../services/api.js';

const LINK_TEXT = 'FontAwesome 5 free icons';

// Renders the description, turning the "FontAwesome 5 free icons" phrase into a link, as in the original.
function Description({ text }) {
  const parts = text.split(LINK_TEXT);
  if (parts.length !== 2) return text;
  return (
    <>
      {parts[0]}
      <a href="https://fontawesome.com/search?ic=free-collection" target="_blank" rel="noreferrer">
        {LINK_TEXT}
      </a>
      {parts[1]}
    </>
  );
}

export default function SkillsOverview() {
  const { data: profile, loading, error } = useApi(api.profile);

  return (
    <section className="overview-section p-3 p-lg-5">
      <div className="container">
        <h2 className="section-title font-weight-bold mb-3">What I do</h2>
        <div className="section-intro mb-5">
          I have more than 10 years' experience building software for clients all over the world. Below is a quick
          overview of my main technical skill sets and technologies I use. Want to find out more about my experience?
          Check out my <Link className="text-link" to="/resume">online resume</Link> and{' '}
          <Link className="text-link" to="/portfolio">project portfolio</Link>.
        </div>

        <LoadState loading={loading} error={error}>
          {profile && (
            <div className="row">
              {profile.skills.map((skill) => (
                <div className="item col-6 col-lg-3" key={skill.title}>
                  <div className="item-inner">
                    <div className="item-icon">
                      {skill.icons.map((icon) => (
                        <i key={icon} className={`${icon} me-2`} />
                      ))}
                    </div>
                    <h3 className="item-title">{skill.title}</h3>
                    <p className="item-desc">
                      <Description text={skill.description} />
                    </p>
                  </div>
                </div>
              ))}
            </div>
          )}
        </LoadState>

        <div className="text-center py-3">
          <Link to="/services" className="btn btn-primary">
            <i className="fas fa-arrow-alt-circle-right me-2" />
            Services &amp; Pricing
          </Link>
        </div>
      </div>
    </section>
  );
}

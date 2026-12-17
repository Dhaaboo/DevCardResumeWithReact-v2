import LoadState from '../components/LoadState.jsx';
import useApi from '../hooks/useApi.js';
import { api } from '../services/api.js';

function Section({ title, children }) {
  return (
    <div className="resume-section mb-5">
      <h3 className="text-uppercase resume-section-heading mb-4">{title}</h3>
      {children}
    </div>
  );
}

export default function Resume() {
  const profileState = useApi(api.profile);
  const resumeState = useApi(api.resume);
  const loading = profileState.loading || resumeState.loading;
  const error = profileState.error || resumeState.error;

  return (
    <section className="resume-section-wrapper p-3 p-lg-5">
      <div className="container">
        <LoadState loading={loading} error={error}>
          {profileState.data && resumeState.data && (
            <ResumeBody profile={profileState.data} resume={resumeState.data} />
          )}
        </LoadState>
      </div>
    </section>
  );
}

function ResumeBody({ profile, resume }) {
  const { contact } = resume;

  return (
    <>
      <div className="resume-title row align-items-center mb-5">
        <div className="col-12 col-md-6 col-lg-8">
          <h2 className="name font-weight-bold mb-1">{profile.name}</h2>
          <div className="tagline mb-3">{profile.title}</div>
          <p className="mb-0">{resume.summary}</p>
        </div>
        <div className="col-12 col-md-6 col-lg-4 text-md-end">
          <img className="resume-profile-image img-fluid rounded" src={profile.resumePhoto} alt={profile.name} />
        </div>
      </div>

      <div className="resume-contact mb-5 small text-muted">
        <span className="me-3"><i className="fas fa-phone-alt me-1" />{contact.phone}</span>
        <span className="me-3"><i className="fas fa-envelope me-1" />{contact.email}</span>
        <span className="me-3"><i className="fas fa-globe me-1" />{contact.website}</span>
        <span><i className="fas fa-map-marker-alt me-1" />{contact.location}</span>
      </div>

      <Section title="Work Experiences">
        {resume.experience.map((job) => (
          <div className="resume-item mb-4" key={`${job.title}-${job.org}`}>
            <div className="row">
              <h4 className="item-title col-12 col-md-6 col-lg-8 mb-2 mb-md-0">{job.title}</h4>
              <div className="item-meta col-12 col-md-6 col-lg-4 text-md-end text-muted">
                {job.org} | {job.period}
              </div>
            </div>
            <p className="mb-2">{job.description}</p>
            {job.highlights.length > 0 && (
              <ul className="mb-0">
                {job.highlights.map((h) => (
                  <li key={h}>{h}</li>
                ))}
              </ul>
            )}
          </div>
        ))}
      </Section>

      <Section title="Projects">
        {resume.projects.map((p) => (
          <div className="resume-item mb-4" key={p.title}>
            <div className="row">
              <h4 className="item-title col-12 col-md-6 col-lg-8 mb-2 mb-md-0">{p.title}</h4>
              <div className="item-meta col-12 col-md-6 col-lg-4 text-md-end text-muted">{p.tag}</div>
            </div>
            <p className="mb-0">{p.description}</p>
          </div>
        ))}
      </Section>

      <Section title="Skills">
        <div className="row">
          <div className="col-md-6">
            <h4 className="item-title">Technical</h4>
            <ul>
              {resume.skills.technical.map((s) => (
                <li key={s}>{s}</li>
              ))}
            </ul>
          </div>
          <div className="col-md-6">
            <h4 className="item-title">Professional</h4>
            <ul>
              {resume.skills.professional.map((s) => (
                <li key={s}>{s}</li>
              ))}
            </ul>
          </div>
        </div>
      </Section>

      <Section title="Education">
        {resume.education.map((e) => (
          <div className="resume-item mb-4" key={e.title}>
            <div className="row">
              <h4 className="item-title col-12 col-md-6 col-lg-8 mb-2 mb-md-0">{e.title}</h4>
              <div className="item-meta col-12 col-md-6 col-lg-4 text-md-end text-muted">{e.period}</div>
            </div>
            <div>{e.org}</div>
          </div>
        ))}
      </Section>

      <Section title="Awards">
        {resume.awards.map((a) => (
          <div className="resume-item mb-3" key={a.title}>
            <h4 className="item-title mb-1">{a.title}</h4>
            <div className="text-muted">{a.org} ({a.year})</div>
          </div>
        ))}
      </Section>

      <Section title="Languages">
        <ul className="mb-0">
          {resume.languages.map((l) => (
            <li key={l.name}>
              {l.name} <span className="text-muted">({l.level})</span>
            </li>
          ))}
        </ul>
      </Section>

      <Section title="Interests">
        <p className="mb-0">{resume.interests.join(' · ')}</p>
      </Section>
    </>
  );
}

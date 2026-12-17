import { useState } from 'react';
import PageHeader from '../components/PageHeader.jsx';
import LoadState from '../components/LoadState.jsx';
import useApi from '../hooks/useApi.js';
import { api } from '../services/api.js';

const emptyForm = { name: '', email: '', service: '', message: '' };

export default function Contact() {
  const profileState = useApi(api.profile);
  const servicesState = useApi(api.services);

  const [form, setForm] = useState(emptyForm);
  const [status, setStatus] = useState('idle'); // idle | sending | sent | error
  const [fieldErrors, setFieldErrors] = useState({});
  const [reference, setReference] = useState(null);
  const [errorMessage, setErrorMessage] = useState('');

  const handleChange = (e) => setForm((f) => ({ ...f, [e.target.name]: e.target.value }));

  const handleSubmit = async (e) => {
    e.preventDefault();
    setStatus('sending');
    setFieldErrors({});
    setErrorMessage('');

    try {
      const result = await api.sendContact({
        name: form.name.trim(),
        email: form.email.trim(),
        service: form.service || null,
        message: form.message.trim(),
      });
      setReference(result.reference);
      setForm(emptyForm);
      setStatus('sent');
    } catch (err) {
      if (err.status === 400 && err.details?.errors) {
        setFieldErrors(err.details.errors); // { fieldName: [messages] }, camelCase keys
        setStatus('error');
      } else {
        setErrorMessage('Something went wrong sending your message. Please try again.');
        setStatus('error');
      }
    }
  };

  const fieldError = (name) => fieldErrors[name]?.[0];
  const profile = profileState.data;

  return (
    <section className="contact-section p-3 p-lg-5">
      <div className="container">
        <PageHeader
          title="Get In Touch"
          intro={
            <>
              <p>
                Interested in hiring me for your project or just want to say hi? You can fill in the contact form below
                or send me an email to{' '}
                {profile && <a className="text-link" href={`mailto:${profile.email}`}>{profile.email}</a>}.
              </p>
              <p className="mb-0">Want to get connected? Follow me on the social channels below.</p>
            </>
          }
        />

        {profile && (
          <ul className="list-inline mb-5">
            {profile.socials.map((s) => (
              <li className="list-inline-item" key={s.label}>
                <a href={s.href} aria-label={s.label} className="fs-4">
                  <i className={`${s.icon} fa-fw`} />
                </a>
              </li>
            ))}
          </ul>
        )}

        {status === 'sent' && (
          <div className="alert alert-success" role="status">
            Thanks! Your message has been received.{' '}
            {reference && <small className="text-muted">Reference: {reference}</small>}
          </div>
        )}
        {status === 'error' && errorMessage && (
          <div className="alert alert-danger" role="alert">{errorMessage}</div>
        )}

        <LoadState loading={servicesState.loading} error={servicesState.error}>
          <form className="contact-form col-lg-8 mx-lg-auto" onSubmit={handleSubmit} noValidate>
            <div className="mb-3">
              <label className="form-label" htmlFor="cname">Name</label>
              <input
                id="cname"
                type="text"
                className={`form-control${fieldError('name') ? ' is-invalid' : ''}`}
                name="name"
                value={form.name}
                onChange={handleChange}
              />
              {fieldError('name') && <div className="invalid-feedback">{fieldError('name')}</div>}
            </div>

            <div className="mb-3">
              <label className="form-label" htmlFor="cemail">Email</label>
              <input
                id="cemail"
                type="email"
                className={`form-control${fieldError('email') ? ' is-invalid' : ''}`}
                name="email"
                value={form.email}
                onChange={handleChange}
              />
              {fieldError('email') && <div className="invalid-feedback">{fieldError('email')}</div>}
            </div>

            <div className="mb-3">
              <label className="form-label" htmlFor="cservice">Service package</label>
              <select id="cservice" className="form-select" name="service" value={form.service} onChange={handleChange}>
                <option value="">Select a service package you're interested in…</option>
                {servicesState.data?.packages.map((p) => (
                  <option key={p.name} value={p.name}>{p.name}</option>
                ))}
                <option value="Not sure">Not sure</option>
              </select>
              <div className="form-text">
                Want to know what's included in each package? Check the Services &amp; Pricing page.
              </div>
            </div>

            <div className="mb-3">
              <label className="form-label" htmlFor="cmessage">Your message</label>
              <textarea
                id="cmessage"
                className={`form-control${fieldError('message') ? ' is-invalid' : ''}`}
                name="message"
                rows={8}
                value={form.message}
                onChange={handleChange}
              />
              {fieldError('message') && <div className="invalid-feedback">{fieldError('message')}</div>}
            </div>

            <button type="submit" className="btn btn-primary py-2 w-100" disabled={status === 'sending'}>
              {status === 'sending' ? 'Sending…' : 'Send Now'}
            </button>
          </form>
        </LoadState>
      </div>
    </section>
  );
}

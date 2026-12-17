// API client for the ASP.NET Core backend. Successful GETs are cached per path, so several
// components can request the same data (e.g. the profile) without extra network calls.

const BASE_URL = import.meta.env.VITE_API_BASE_URL ?? '/api';
const cache = new Map();

async function parseResponse(res) {
  const body = await res.json().catch(() => null);
  if (!res.ok) {
    const error = new Error(body?.title ?? `Request failed with status ${res.status}`);
    error.status = res.status;
    error.details = body; // ProblemDetails from the API, including field errors
    throw error;
  }
  return body;
}

function get(path) {
  if (!cache.has(path)) {
    const request = fetch(`${BASE_URL}${path}`, { headers: { Accept: 'application/json' } }).then(parseResponse);
    request.catch(() => cache.delete(path)); // failed requests are not cached, so they can be retried
    cache.set(path, request);
  }
  return cache.get(path);
}

export const api = {
  profile: () => get('/profile'),
  projects: () => get('/projects'),
  project: (slug) => get(`/projects/${encodeURIComponent(slug)}`),
  blog: () => get('/blog'),
  blogPost: (slug) => get(`/blog/${encodeURIComponent(slug)}`),
  services: () => get('/services'),
  resume: () => get('/resume'),
  testimonials: () => get('/testimonials'),
  sendContact: (payload) =>
    fetch(`${BASE_URL}/contact`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
      body: JSON.stringify(payload),
    }).then(parseResponse),
};

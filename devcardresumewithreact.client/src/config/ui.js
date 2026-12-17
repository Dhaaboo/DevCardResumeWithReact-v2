// UI configuration only (menus, filter labels). All content comes from the API.

export const navItems = [
  { to: '/', label: 'About Me', icon: 'fas fa-user', end: true },
  { to: '/portfolio', label: 'Portfolio', icon: 'fas fa-laptop-code' },
  { to: '/services', label: 'Services & Pricing', icon: 'fas fa-briefcase' },
  { to: '/resume', label: 'Resume', icon: 'fas fa-file-alt' },
  { to: '/blog', label: 'Blog', icon: 'fas fa-blog' },
  { to: '/contact', label: 'Contact', icon: 'fas fa-envelope-open-text' },
];

export const moreItems = [
  { to: '/home-2', label: 'Home 2' },
  { to: '/project/project-1', label: 'Project Page' },
  { to: '/blog', label: 'Blog Home 1' },
  { to: '/blog-alt', label: 'Blog Home 2' },
  { to: '/blog/top-3-javascript-frameworks', label: 'Blog Post' },
];

// `key` must match a category value used by the API (ProjectSummary.categories).
export const portfolioFilters = [
  { key: '*', label: 'All' },
  { key: 'webapp', label: 'Web App' },
  { key: 'mobileapp', label: 'Mobile App' },
  { key: 'frontend', label: 'Frontend' },
  { key: 'backend', label: 'Backend' },
];

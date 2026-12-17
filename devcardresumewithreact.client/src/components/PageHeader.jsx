// Shared section heading used across inner pages.
export default function PageHeader({ title, intro, className = '' }) {
  return (
    <div className={`mb-5 ${className}`}>
      <h2 className="section-title font-weight-bold mb-3">{title}</h2>
      {intro && <div className="section-intro">{intro}</div>}
    </div>
  );
}

import { Link } from 'react-router-dom';

export default function NotFound() {
  return (
    <section className="p-3 p-lg-5 text-center">
      <div className="container">
        <h2 className="font-weight-bold">Page not found</h2>
        <p className="mb-4">The page you're looking for doesn't exist.</p>
        <Link to="/" className="btn btn-primary">Back to home</Link>
      </div>
    </section>
  );
}

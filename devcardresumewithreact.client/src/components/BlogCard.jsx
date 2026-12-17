import { Link } from 'react-router-dom';

export default function BlogCard({ post }) {
  const href = `/blog/${post.slug}`;

  return (
    <div className="card blog-post-card h-100">
      <img className="card-img-top" src={post.image} alt={post.title} />
      <div className="card-body">
        <h5 className="card-title">
          <Link className="theme-link" to={href}>{post.title}</Link>
        </h5>
        <p className="card-text">{post.excerpt}</p>
        <p className="mb-2">
          <Link className="text-link" to={href}>Read more &rarr;</Link>
        </p>
        <small className="text-muted">Published {post.publishedAgo}</small>
      </div>
    </div>
  );
}

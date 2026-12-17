import { Link } from 'react-router-dom';
import PageHeader from '../components/PageHeader.jsx';
import LoadState from '../components/LoadState.jsx';
import useApi from '../hooks/useApi.js';
import { api } from '../services/api.js';

// Blog Home 2 (blog-home-alt.html): list layout with post metadata.
export default function BlogHomeAlt() {
  const { data: posts, loading, error } = useApi(api.blog);

  return (
    <section className="blog-section-alt p-3 p-lg-5">
      <div className="container">
        <PageHeader title="Blog" intro="A blog about software development and life." />
        <LoadState loading={loading} error={error}>
          {posts?.map((post) => (
            <article className="blog-list-item py-4 border-bottom" key={post.slug}>
              <h3 className="h4 mb-2">
                <Link className="theme-link" to={`/blog/${post.slug}`}>{post.title}</Link>
              </h3>
              <div className="meta text-muted small mb-2">
                Published {post.publishedAgo} <span className="mx-2">·</span>
                {post.readTime} read <span className="mx-2">·</span>
                {post.comments} {post.comments === 1 ? 'comment' : 'comments'}
              </div>
              <p className="mb-0">{post.excerpt}</p>
            </article>
          ))}
        </LoadState>
      </div>
    </section>
  );
}

import PageHeader from '../components/PageHeader.jsx';
import BlogCard from '../components/BlogCard.jsx';
import LoadState from '../components/LoadState.jsx';
import useApi from '../hooks/useApi.js';
import { api } from '../services/api.js';

// Blog Home 1: card grid.
export default function BlogHome() {
  const { data: posts, loading, error } = useApi(api.blog);

  return (
    <section className="blog-section p-3 p-lg-5">
      <div className="container">
        <PageHeader title="Blog" intro="A blog about software development and life." />
        <LoadState loading={loading} error={error}>
          {posts && (
            <div className="row">
              {posts.map((post) => (
                <div className="col-md-6 col-lg-4 mb-5" key={post.slug}>
                  <BlogCard post={post} />
                </div>
              ))}
            </div>
          )}
        </LoadState>
      </div>
    </section>
  );
}

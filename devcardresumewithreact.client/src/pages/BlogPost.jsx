import { useMemo } from 'react';
import { Link, useParams } from 'react-router-dom';
import hljs from 'highlight.js/lib/core';
import javascript from 'highlight.js/lib/languages/javascript';
import 'highlight.js/styles/monokai-sublime.css';
import LoadState from '../components/LoadState.jsx';
import NotFound from './NotFound.jsx';
import useApi from '../hooks/useApi.js';
import { api } from '../services/api.js';

hljs.registerLanguage('javascript', javascript);

export default function BlogPost() {
  const { slug } = useParams();
  const { data: post, loading, error } = useApi(() => api.blogPost(slug), [slug]);

  if (error?.status === 404) return <NotFound />;

  return (
    <LoadState loading={loading} error={error}>
      {post && <Article post={post} />}
    </LoadState>
  );
}

function Article({ post }) {
  // highlight.js escapes the source, so the output is safe to inject as HTML.
  const highlighted = useMemo(
    () => (post.code ? hljs.highlight(post.code.text, { language: post.code.language }).value : null),
    [post]
  );

  return (
    <article className="blog-post p-3 p-lg-5">
      <div className="container">
        <Link to="/blog" className="text-link d-inline-block mb-4">
          <i className="fas fa-arrow-left me-2" />
          Back to blog
        </Link>
        <h2 className="section-title font-weight-bold mb-2">{post.title}</h2>
        <div className="meta text-muted small mb-4">
          Published {post.publishedAgo} <span className="mx-2">·</span>
          {post.readTime} read <span className="mx-2">·</span>
          {post.comments} {post.comments === 1 ? 'comment' : 'comments'}
        </div>
        <img src={post.image} className="img-fluid rounded mb-4" alt={post.title} />
        {post.body.map((para, i) => (
          <p key={i}>{para}</p>
        ))}

        {highlighted && (
          <pre className="rounded p-3 mb-4">
            <code className={`hljs language-${post.code.language}`} dangerouslySetInnerHTML={{ __html: highlighted }} />
          </pre>
        )}

        <blockquote className="blockquote my-4 ps-3 border-start border-4">
          You might not think that programmers are artists, but programming is an extremely creative profession. It's
          logic-based creativity.
        </blockquote>
      </div>
    </article>
  );
}

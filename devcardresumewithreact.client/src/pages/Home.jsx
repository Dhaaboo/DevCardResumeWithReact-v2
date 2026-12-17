import { Link } from 'react-router-dom';
import AboutTeaser from '../components/AboutTeaser.jsx';
import SkillsOverview from '../components/SkillsOverview.jsx';
import TestimonialCarousel from '../components/TestimonialCarousel.jsx';
import FeaturedProjects from '../components/FeaturedProjects.jsx';
import BlogCard from '../components/BlogCard.jsx';
import LoadState from '../components/LoadState.jsx';
import useApi from '../hooks/useApi.js';
import { api } from '../services/api.js';

export default function Home() {
  const { data: posts, loading, error } = useApi(api.blog);

  return (
    <>
      <AboutTeaser />
      <SkillsOverview />

      <div className="container"><hr /></div>

      <section className="testimonials-section p-3 p-lg-5">
        <div className="container">
          <h2 className="section-title font-weight-bold mb-5">Testimonials</h2>
          <TestimonialCarousel />
        </div>
      </section>

      <div className="container"><hr /></div>

      <FeaturedProjects />

      <section className="latest-blog-section p-3 p-lg-5">
        <div className="container">
          <h2 className="section-title font-weight-bold mb-5">Latest Blog Posts</h2>
          <LoadState loading={loading} error={error}>
            {posts && (
              <div className="row">
                {posts.slice(0, 3).map((post) => (
                  <div className="col-md-4 mb-5" key={post.slug}>
                    <BlogCard post={post} />
                  </div>
                ))}
              </div>
            )}
          </LoadState>
          <div className="text-center py-3">
            <Link to="/blog" className="btn btn-primary">
              <i className="fas fa-arrow-alt-circle-right me-2" />
              View Blog
            </Link>
          </div>
        </div>
      </section>
    </>
  );
}

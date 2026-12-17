import AboutTeaser from '../components/AboutTeaser.jsx';
import SkillsOverview from '../components/SkillsOverview.jsx';
import TestimonialCarousel from '../components/TestimonialCarousel.jsx';
import FeaturedProjects from '../components/FeaturedProjects.jsx';

// Alternate homepage (index-2.html): same sections as Home, without the latest-blog block.
export default function HomeAlt() {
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
    </>
  );
}

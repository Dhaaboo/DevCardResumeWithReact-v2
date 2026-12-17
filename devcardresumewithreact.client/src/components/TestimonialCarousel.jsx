import { Swiper, SwiperSlide } from 'swiper/react';
import { Autoplay, Pagination } from 'swiper/modules';
import 'swiper/css';
import 'swiper/css/pagination';
import LoadState from './LoadState.jsx';
import useApi from '../hooks/useApi.js';
import { api } from '../services/api.js';

// Swiper carousel with responsive breakpoints.
export default function TestimonialCarousel() {
  const { data: testimonials, loading, error } = useApi(api.testimonials);

  return (
    <div className="testiomonial-carousel-container">
      <LoadState loading={loading} error={error}>
        {testimonials && (
          <Swiper
            className="testimonial-carousel"
            modules={[Autoplay, Pagination]}
            loop
            autoplay={{ delay: 4000, disableOnInteraction: false }}
            pagination={{ clickable: true }}
            spaceBetween={30}
            speed={800}
            grabCursor
            breakpoints={{
              0: { slidesPerView: 1 },
              768: { slidesPerView: 2 },
              1200: { slidesPerView: 3 },
            }}
          >
            {testimonials.map((t, i) => (
              <SwiperSlide key={`${t.name}-${i}`}>
                <div className="item">
                  <div className="item-inner">
                    <div className="quote-holder">
                      <blockquote className="quote-content">{t.quote}</blockquote>
                      <i className="fas fa-quote-left" />
                    </div>
                    <div className="source-holder">
                      <div className="source-profile">
                        <img src={t.image} alt={t.name} />
                      </div>
                      <div className="meta">
                        <div className="name">{t.name}</div>
                        <div className="info">{t.role}</div>
                      </div>
                    </div>
                  </div>
                </div>
              </SwiperSlide>
            ))}
          </Swiper>
        )}
      </LoadState>
    </div>
  );
}

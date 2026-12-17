import { Link } from 'react-router-dom';
import PageHeader from '../components/PageHeader.jsx';
import PricingTable from '../components/PricingTable.jsx';
import LoadState from '../components/LoadState.jsx';
import useApi from '../hooks/useApi.js';
import { api } from '../services/api.js';

export default function Services() {
  const { data: services, loading, error } = useApi(api.services);

  return (
    <section className="services-section p-3 p-lg-5">
      <div className="container">
        <PageHeader
          title="Services & Pricing"
          intro={
            <>
              <p>
                I have 10+ years of development experience building software for the web and mobile devices. You can
                take a look at my <Link className="text-link" to="/portfolio">project portfolio</Link> and{' '}
                <Link className="text-link" to="/resume">online resume</Link> to find out more about my skills and
                experiences.
              </p>
              <p className="mb-0">
                I'm currently taking on freelance software development work. You're welcome to contact me for a custom
                quote for your project. I also offer development service packages with fixed pricing.
              </p>
            </>
          }
        />

        <div className="text-center mb-5">
          <Link to="/contact" className="btn btn-primary">
            <i className="fas fa-paper-plane me-2" />
            Hire Me
          </Link>
        </div>

        <h3 className="text-center mb-4">Service Packages</h3>
        <LoadState loading={loading} error={error}>
          {services && <PricingTable packages={services.packages} features={services.features} />}
        </LoadState>
      </div>
    </section>
  );
}

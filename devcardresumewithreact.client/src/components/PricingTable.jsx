import { useState } from 'react';

// Package tabs and the comparison table. Data is passed in from the Services page (fetched from the API).
export default function PricingTable({ packages, features }) {
  const [active, setActive] = useState(0);
  const colClass = (i) => `pricing-data ${i === active ? '' : 'mobile-is-hidden'}`;

  return (
    <>
      <div className="pricing-tabs d-block d-md-none mb-3">
        {packages.map((pkg, i) => (
          <a
            key={pkg.name}
            href="#"
            className={`pricing-tab mb-2${i === active ? ' active' : ''}`}
            onClick={(e) => {
              e.preventDefault();
              setActive(i);
            }}
          >
            {pkg.name}
          </a>
        ))}
      </div>

      <div className="table-responsive">
        <table className="pricing-table table-bordered">
          <thead>
            <tr>
              <th scope="col" className="pricing-0-data theme-bg-light" />
              {packages.map((pkg, i) => (
                <th key={pkg.name} scope="col" className={`pricing-package-title ${colClass(i)}`}>
                  {pkg.name}
                </th>
              ))}
            </tr>
          </thead>
          <tbody>
            <tr>
              <th scope="row" className="pricing-0-data">Package Price</th>
              {packages.map((pkg, i) => (
                <td key={pkg.name} className={colClass(i)}>
                  <span className="price-number">{pkg.price}</span>
                </td>
              ))}
            </tr>
            <tr>
              <th scope="row" className="pricing-0-data">Details</th>
              {packages.map((pkg, i) => (
                <td key={pkg.name} className={colClass(i)}>
                  <span className="pricing-package-desc">{pkg.description}</span>
                </td>
              ))}
            </tr>
            {features.map((f) => (
              <tr key={f.name}>
                <th scope="row" className="pricing-feature-row-name pricing-0-data">
                  {f.name}
                  {f.description && (
                    <>
                      <br />
                      <small className="feature-desc fw-normal text-muted">{f.description}</small>
                    </>
                  )}
                </th>
                {f.included.map((ok, i) => (
                  <td key={packages[i].name} className={colClass(i)}>
                    {ok ? <i className="fas fa-check text-primary" /> : <span className="text-muted">–</span>}
                  </td>
                ))}
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </>
  );
}

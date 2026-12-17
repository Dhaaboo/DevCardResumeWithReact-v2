import { Routes, Route } from 'react-router-dom';
import Layout from './components/Layout.jsx';
import Home from './pages/Home.jsx';
import HomeAlt from './pages/HomeAlt.jsx';
import Portfolio from './pages/Portfolio.jsx';
import ProjectDetails from './pages/ProjectDetails.jsx';
import Services from './pages/Services.jsx';
import Resume from './pages/Resume.jsx';
import BlogHome from './pages/BlogHome.jsx';
import BlogHomeAlt from './pages/BlogHomeAlt.jsx';
import BlogPost from './pages/BlogPost.jsx';
import Contact from './pages/Contact.jsx';
import NotFound from './pages/NotFound.jsx';

export default function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<Home />} />
        <Route path="home-2" element={<HomeAlt />} />
        <Route path="portfolio" element={<Portfolio />} />
        <Route path="project/:slug" element={<ProjectDetails />} />
        <Route path="services" element={<Services />} />
        <Route path="resume" element={<Resume />} />
        <Route path="blog" element={<BlogHome />} />
        <Route path="blog-alt" element={<BlogHomeAlt />} />
        <Route path="blog/:slug" element={<BlogPost />} />
        <Route path="contact" element={<Contact />} />
        <Route path="*" element={<NotFound />} />
      </Route>
    </Routes>
  );
}

import { Outlet } from 'react-router-dom';
import Sidebar from './Sidebar.jsx';
import Footer from './Footer.jsx';
import ThemeSwitcher from './ThemeSwitcher.jsx';

// Persistent shell: sidebar, page content (Outlet), footer, and the colour panel stay across routes.
export default function Layout() {
  return (
    <>
      <Sidebar />
      <div className="main-wrapper">
        <Outlet />
        <Footer />
      </div>
      <ThemeSwitcher />
    </>
  );
}

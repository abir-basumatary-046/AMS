import React from "react";
import { Routes, Route, Link } from "react-router-dom";
import EmployeesPage from "./pages/EmployeesPage";
import AssetsPage from "./pages/AssetsPage";
import Dashboard from "./pages/Dashboard";

export default function App() {
  return (
    <div className="app-container">
      <nav
        className="navbar is-light"
        role="navigation"
        aria-label="main navigation"
      >
        <div className="navbar-brand">
          <Link to="/" className="navbar-item" style={{ fontWeight: 700 }}>
            AMS
          </Link>
          <a
            role="button"
            className="navbar-burger"
            aria-label="menu"
            aria-expanded="false"
            data-target="navMenu"
          >
            <span aria-hidden="true"></span>
            <span aria-hidden="true"></span>
            <span aria-hidden="true"></span>
          </a>
        </div>

        <div id="navMenu" className="navbar-menu">
          <div className="navbar-start">
            <Link to="/" className="navbar-item">
              Dashboard
            </Link>
            <Link to="/employees" className="navbar-item">
              Employees
            </Link>
            <Link to="/assets" className="navbar-item">
              Assets
            </Link>
          </div>
        </div>
      </nav>
      <main style={{ padding: 12 }}>
        <Routes>
          <Route path="/" element={<Dashboard />} />
          <Route path="/employees" element={<EmployeesPage />} />
          <Route path="/assets" element={<AssetsPage />} />
        </Routes>
      </main>
    </div>
  );
}

import React from 'react';
import { Navigate, Route, Routes } from 'react-router-dom';
import ProtectedRoute from '../guards/ProtectedRoute';
import RoleGuard from '../guards/RoleGuard';
import AuthLayout from '../layouts/AuthLayout';
import MainLayout from '../layouts/MainLayout';
import Login from '../pages/Login';
import AdminDashboard from '../pages/AdminDashboard';
import ManagerDashboard from '../pages/ManagerDashboard';
import ClerkDashboard from '../pages/ClerkDashboard';
import Unauthorized from '../pages/Unauthorized';
import { useAuth } from '../hooks/useAuth';

/**
 * Root-level route configuration.
 * - Public routes: /login
 * - Protected routes: all /dashboard/* and /users
 * - Role-guarded routes enforce RBAC at the component level
 */
const AppRoutes: React.FC = () => {
  const { user } = useAuth();

  // Smart redirect from "/" based on role
  const defaultDashboard = () => {
    if (!user) return '/login';
    if (user.role === 'SystemAdmin') return '/dashboard/admin';
    if (user.role === 'RegionalManager') return '/dashboard/regional';
    return '/dashboard/store';
  };

  return (
    <Routes>
      {/* ── Public ───────────────────────────────────── */}
      <Route element={<AuthLayout />}>
        <Route path="/login" element={<Login />} />
      </Route>

      {/* ── Protected (must be authenticated) ─────── */}
      <Route element={<ProtectedRoute />}>
        <Route element={<MainLayout />}>
          {/* Admin: platform-wide overview */}
          <Route
            path="/dashboard/admin"
            element={
              <RoleGuard allowedRoles={['SystemAdmin']}>
                <AdminDashboard />
              </RoleGuard>
            }
          />

          {/* Regional Manager: regional stats */}
          <Route
            path="/dashboard/regional"
            element={
              <RoleGuard allowedRoles={['SystemAdmin', 'RegionalManager']}>
                <ManagerDashboard />
              </RoleGuard>
            }
          />

          {/* Store Clerk: single-store view */}
          <Route
            path="/dashboard/store"
            element={
              <RoleGuard allowedRoles={['SystemAdmin', 'RegionalManager', 'StoreClerk']}>
                <ClerkDashboard />
              </RoleGuard>
            }
          />

          <Route path="/unauthorized" element={<Unauthorized />} />

          {/* Catch-all: redirect to role-appropriate dashboard */}
          <Route path="*" element={<Navigate to={defaultDashboard()} replace />} />
        </Route>
      </Route>

      {/* Root redirect */}
      <Route path="/" element={<Navigate to={defaultDashboard()} replace />} />
    </Routes>
  );
};

export default AppRoutes;


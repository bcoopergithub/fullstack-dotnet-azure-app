import React from 'react';
import { NavLink, useNavigate } from 'react-router-dom';
import { useAuth } from '../../hooks/useAuth';
import type { Role } from '../../types/auth';

interface NavItem {
  label: string;
  path: string;
  icon: string;
  allowedRoles: Role[];
}

const NAV_ITEMS: NavItem[] = [
  { label: 'Platform Overview', path: '/dashboard/admin',   icon: '🌐', allowedRoles: ['SystemAdmin'] },
  { label: 'Regional Stats',    path: '/dashboard/regional', icon: '📊', allowedRoles: ['SystemAdmin', 'RegionalManager'] },
  { label: 'My Store',          path: '/dashboard/store',    icon: '🏪', allowedRoles: ['SystemAdmin', 'RegionalManager', 'StoreClerk'] },
  { label: 'Users',             path: '/users',              icon: '👥', allowedRoles: ['SystemAdmin', 'RegionalManager'] },
];

const Sidebar: React.FC = () => {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const visibleItems = NAV_ITEMS.filter(
    (item) => user && item.allowedRoles.includes(user.role)
  );

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  const roleBadgeColor: Record<Role, string> = {
    SystemAdmin:     'bg-purple-100 text-purple-800',
    RegionalManager: 'bg-blue-100 text-blue-800',
    StoreClerk:      'bg-green-100 text-green-800',
  };

  return (
    <aside className="flex h-screen w-64 flex-col bg-gray-900 text-white">
      {/* Logo */}
      <div className="flex items-center gap-3 border-b border-gray-700 px-6 py-5">
        <div className="flex h-9 w-9 items-center justify-center rounded-lg bg-brand-600 text-lg font-bold">
          S
        </div>
        <div>
          <p className="text-sm font-semibold leading-none">SaaS Dashboard</p>
          <p className="text-xs text-gray-400">{user?.tenantName}</p>
        </div>
      </div>

      {/* Nav */}
      <nav className="flex-1 space-y-1 px-3 py-4">
        {visibleItems.map((item) => (
          <NavLink
            key={item.path}
            to={item.path}
            className={({ isActive }) =>
              `flex items-center gap-3 rounded-lg px-3 py-2.5 text-sm font-medium transition-colors ${
                isActive
                  ? 'bg-brand-600 text-white'
                  : 'text-gray-300 hover:bg-gray-800 hover:text-white'
              }`
            }
          >
            <span className="text-base">{item.icon}</span>
            {item.label}
          </NavLink>
        ))}
      </nav>

      {/* User profile footer */}
      <div className="border-t border-gray-700 px-4 py-4">
        <div className="mb-3 flex items-center gap-3">
          <div className="flex h-9 w-9 items-center justify-center rounded-full bg-gray-600 text-sm font-semibold uppercase">
            {user?.fullName.charAt(0)}
          </div>
          <div className="min-w-0">
            <p className="truncate text-sm font-medium">{user?.fullName}</p>
            <span className={`rounded-full px-2 py-0.5 text-xs font-medium ${user ? roleBadgeColor[user.role] : ''}`}>
              {user?.role}
            </span>
          </div>
        </div>
        <button
          onClick={handleLogout}
          className="w-full rounded-lg px-3 py-2 text-left text-sm text-gray-400 transition-colors hover:bg-gray-800 hover:text-white"
        >
          🚪 Sign out
        </button>
      </div>
    </aside>
  );
};

export default Sidebar;


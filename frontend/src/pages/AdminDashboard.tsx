import React, { useEffect, useState } from 'react';
import { dashboardApi } from '../api/dashboardApi';
import SalesChart from '../components/dashboard/SalesChart';
import StatsCard from '../components/common/StatsCard';
import { useAuth } from '../hooks/useAuth';

interface PlatformOverview {
  totalTenants: number;
  totalUsers: number;
  totalStores: number;
  totalRevenue: number;
  revenueGrowthPercent: number;
  topTenants: { tenantName: string; storeCount: number; totalRevenue: number }[];
  revenueTrend: { date: string; revenue: number; transactions: number }[];
}

const AdminDashboard: React.FC = () => {
  const { user } = useAuth();
  const [data, setData] = useState<PlatformOverview | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    dashboardApi.getPlatformOverview()
      .then(setData)
      .catch(() => setError('Failed to load platform overview.'))
      .finally(() => setLoading(false));
  }, []);

  if (loading) return <PageLoader />;
  if (error) return <ErrorBanner message={error} />;
  if (!data) return null;

  return (
    <div className="p-8">
      {/* Header */}
      <div className="mb-8">
        <h1 className="text-2xl font-bold text-gray-900">Platform Overview</h1>
        <p className="text-sm text-gray-500">Welcome back, {user?.fullName} · System Administrator</p>
      </div>

      {/* KPI Cards */}
      <div className="mb-8 grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-4">
        <StatsCard
          title="Total Tenants"
          value={data.totalTenants}
          icon="🏢"
          colorClass="bg-purple-50 text-purple-600"
        />
        <StatsCard
          title="Total Users"
          value={data.totalUsers}
          icon="👥"
          colorClass="bg-blue-50 text-blue-600"
        />
        <StatsCard
          title="Total Stores"
          value={data.totalStores}
          icon="🏪"
          colorClass="bg-green-50 text-green-600"
        />
        <StatsCard
          title="Total Revenue"
          value={`$${data.totalRevenue.toLocaleString('en-AU', { maximumFractionDigits: 0 })}`}
          icon="💰"
          trend={data.revenueGrowthPercent}
          colorClass="bg-amber-50 text-amber-600"
        />
      </div>

      {/* Revenue Trend Chart */}
      <div className="mb-8">
        <SalesChart data={data.revenueTrend} title="Revenue Trend (Last 14 Days)" />
      </div>

      {/* Top Tenants Table */}
      <div className="rounded-xl border border-gray-200 bg-white shadow-sm">
        <div className="border-b border-gray-200 px-6 py-4">
          <h3 className="text-base font-semibold text-gray-800">Top Tenants by Revenue</h3>
        </div>
        <div className="overflow-x-auto">
          <table className="w-full text-sm">
            <thead className="bg-gray-50 text-xs font-medium uppercase tracking-wide text-gray-500">
              <tr>
                <th className="px-6 py-3 text-left">Tenant</th>
                <th className="px-6 py-3 text-right">Stores</th>
                <th className="px-6 py-3 text-right">Revenue</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-100">
              {data.topTenants.map((t, i) => (
                <tr key={i} className="hover:bg-gray-50">
                  <td className="px-6 py-4 font-medium text-gray-900">{t.tenantName}</td>
                  <td className="px-6 py-4 text-right text-gray-600">{t.storeCount}</td>
                  <td className="px-6 py-4 text-right font-semibold text-gray-900">
                    ${t.totalRevenue.toLocaleString('en-AU', { maximumFractionDigits: 0 })}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
};

const PageLoader = () => (
  <div className="flex h-full items-center justify-center">
    <div className="h-10 w-10 animate-spin rounded-full border-4 border-brand-500 border-t-transparent" />
  </div>
);

const ErrorBanner = ({ message }: { message: string }) => (
  <div className="m-8 rounded-xl border border-red-200 bg-red-50 p-6 text-sm text-red-700">{message}</div>
);

export default AdminDashboard;


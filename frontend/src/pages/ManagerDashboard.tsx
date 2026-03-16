import React, { useEffect, useState } from 'react';
import { dashboardApi } from '../api/dashboardApi';
import SalesChart from '../components/dashboard/SalesChart';
import StatsCard from '../components/common/StatsCard';
import { useAuth } from '../hooks/useAuth';

interface StoreRanking {
  storeId: string;
  storeName: string;
  region: string;
  totalRevenue: number;
  totalTransactions: number;
  avgTransactionValue: number;
}

interface RegionalStats {
  region: string;
  storeCount: number;
  totalRevenue: number;
  revenueGrowthPercent: number;
  storeRankings: StoreRanking[];
  revenueTrend: { date: string; revenue: number; transactions: number }[];
}

const ManagerDashboard: React.FC = () => {
  const { user } = useAuth();
  const [data, setData] = useState<RegionalStats | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    dashboardApi.getRegionalStats(user?.region)
      .then(setData)
      .catch(() => setError('Failed to load regional stats.'))
      .finally(() => setLoading(false));
  }, [user?.region]);

  if (loading) return <PageLoader />;
  if (error) return <ErrorBanner message={error} />;
  if (!data) return null;

  return (
    <div className="p-8">
      {/* Header */}
      <div className="mb-8">
        <h1 className="text-2xl font-bold text-gray-900">
          Regional Dashboard
          {data.region && (
            <span className="ml-3 rounded-full bg-blue-100 px-3 py-1 text-sm font-medium text-blue-800">
              {data.region}
            </span>
          )}
        </h1>
        <p className="text-sm text-gray-500">Welcome back, {user?.fullName} · Regional Manager</p>
      </div>

      {/* KPIs */}
      <div className="mb-8 grid grid-cols-1 gap-5 sm:grid-cols-3">
        <StatsCard
          title="Stores in Region"
          value={data.storeCount}
          icon="🏪"
          colorClass="bg-blue-50 text-blue-600"
        />
        <StatsCard
          title="Total Revenue"
          value={`$${data.totalRevenue.toLocaleString('en-AU', { maximumFractionDigits: 0 })}`}
          icon="💰"
          trend={data.revenueGrowthPercent}
          colorClass="bg-green-50 text-green-600"
        />
        <StatsCard
          title="Avg Revenue / Store"
          value={data.storeCount > 0
            ? `$${(data.totalRevenue / data.storeCount).toLocaleString('en-AU', { maximumFractionDigits: 0 })}`
            : '$0'}
          icon="📊"
          colorClass="bg-amber-50 text-amber-600"
        />
      </div>

      {/* Revenue Trend */}
      <div className="mb-8">
        <SalesChart data={data.revenueTrend} title={`Revenue Trend — ${data.region || 'All Regions'} (Last 14 Days)`} />
      </div>

      {/* Store Leaderboard */}
      <div className="rounded-xl border border-gray-200 bg-white shadow-sm">
        <div className="border-b border-gray-200 px-6 py-4">
          <h3 className="text-base font-semibold text-gray-800">Store Performance Ranking</h3>
        </div>
        <div className="overflow-x-auto">
          <table className="w-full text-sm">
            <thead className="bg-gray-50 text-xs font-medium uppercase tracking-wide text-gray-500">
              <tr>
                <th className="px-6 py-3 text-left">Rank</th>
                <th className="px-6 py-3 text-left">Store</th>
                <th className="px-6 py-3 text-left">Region</th>
                <th className="px-6 py-3 text-right">Transactions</th>
                <th className="px-6 py-3 text-right">Avg Value</th>
                <th className="px-6 py-3 text-right">Revenue</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-100">
              {data.storeRankings.map((store, i) => (
                <tr key={store.storeId} className="hover:bg-gray-50">
                  <td className="px-6 py-4">
                    <span className={`inline-flex h-7 w-7 items-center justify-center rounded-full text-xs font-bold
                      ${i === 0 ? 'bg-amber-100 text-amber-700'
                        : i === 1 ? 'bg-gray-100 text-gray-600'
                        : i === 2 ? 'bg-orange-100 text-orange-700'
                        : 'text-gray-400'}`}>
                      {i + 1}
                    </span>
                  </td>
                  <td className="px-6 py-4 font-medium text-gray-900">{store.storeName}</td>
                  <td className="px-6 py-4 text-gray-500">{store.region}</td>
                  <td className="px-6 py-4 text-right text-gray-600">{store.totalTransactions}</td>
                  <td className="px-6 py-4 text-right text-gray-600">
                    ${store.avgTransactionValue.toFixed(2)}
                  </td>
                  <td className="px-6 py-4 text-right font-semibold text-gray-900">
                    ${store.totalRevenue.toLocaleString('en-AU', { maximumFractionDigits: 0 })}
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

export default ManagerDashboard;


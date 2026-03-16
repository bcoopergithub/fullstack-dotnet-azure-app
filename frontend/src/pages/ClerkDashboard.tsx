import React, { useEffect, useState } from 'react';
import { dashboardApi } from '../api/dashboardApi';
import SalesChart from '../components/dashboard/SalesChart';
import StatsCard from '../components/common/StatsCard';
import { useAuth } from '../hooks/useAuth';

interface TopProduct {
  productName: string;
  category: string;
  quantitySold: number;
  revenue: number;
}

interface StoreList {
  storeId: string;
  storeName: string;
  region: string;
}

interface ClerkData {
  storeName: string;
  region: string;
  todayRevenue: number;
  todayTransactions: number;
  weekRevenue: number;
  monthRevenue: number;
  last7DaysTrend: { date: string; revenue: number; transactions: number }[];
  topProducts: TopProduct[];
}

const ClerkDashboard: React.FC = () => {
  const { user } = useAuth();
  const [stores, setStores] = useState<StoreList[]>([]);
  const [selectedStoreId, setSelectedStoreId] = useState<string>('');
  const [data, setData] = useState<ClerkData | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  // Load accessible stores first
  useEffect(() => {
    dashboardApi.getAccessibleStores()
      .then((list: StoreList[]) => {
        setStores(list);
        if (list.length > 0) setSelectedStoreId(list[0].storeId);
      })
      .catch(() => setError('Failed to load stores.'))
      .finally(() => setLoading(false));
  }, []);

  // Load dashboard when store selected
  useEffect(() => {
    if (!selectedStoreId) return;
    setLoading(true);
    dashboardApi.getStoreDashboard(selectedStoreId)
      .then(setData)
      .catch(() => setError('Failed to load store dashboard.'))
      .finally(() => setLoading(false));
  }, [selectedStoreId]);

  if (loading && !data) return <PageLoader />;

  return (
    <div className="p-8">
      {/* Header */}
      <div className="mb-8 flex flex-wrap items-start justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">
            {data?.storeName ?? 'Store Dashboard'}
          </h1>
          <p className="text-sm text-gray-500">
            Welcome back, {user?.fullName} · Store Clerk
            {data?.region && ` · ${data.region}`}
          </p>
        </div>
        {/* Store selector */}
        {stores.length > 1 && (
          <select
            value={selectedStoreId}
            onChange={(e) => setSelectedStoreId(e.target.value)}
            className="rounded-lg border border-gray-300 px-3 py-2 text-sm focus:border-brand-500 focus:ring-2 focus:ring-brand-100 outline-none"
          >
            {stores.map((s) => (
              <option key={s.storeId} value={s.storeId}>{s.storeName}</option>
            ))}
          </select>
        )}
      </div>

      {error && <ErrorBanner message={error} />}

      {data && (
        <>
          {/* KPIs */}
          <div className="mb-8 grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-4">
            <StatsCard
              title="Today's Revenue"
              value={`$${data.todayRevenue.toLocaleString('en-AU', { maximumFractionDigits: 0 })}`}
              icon="📅"
              colorClass="bg-green-50 text-green-600"
            />
            <StatsCard
              title="Today's Transactions"
              value={data.todayTransactions}
              icon="🛒"
              colorClass="bg-blue-50 text-blue-600"
            />
            <StatsCard
              title="This Week"
              value={`$${data.weekRevenue.toLocaleString('en-AU', { maximumFractionDigits: 0 })}`}
              icon="📆"
              colorClass="bg-amber-50 text-amber-600"
            />
            <StatsCard
              title="This Month"
              value={`$${data.monthRevenue.toLocaleString('en-AU', { maximumFractionDigits: 0 })}`}
              icon="💰"
              colorClass="bg-purple-50 text-purple-600"
            />
          </div>

          {/* 7-Day Trend */}
          <div className="mb-8">
            <SalesChart data={data.last7DaysTrend} title="Last 7 Days Revenue Trend" />
          </div>

          {/* Top Products */}
          <div className="rounded-xl border border-gray-200 bg-white shadow-sm">
            <div className="border-b border-gray-200 px-6 py-4">
              <h3 className="text-base font-semibold text-gray-800">Top Selling Products</h3>
            </div>
            <div className="overflow-x-auto">
              <table className="w-full text-sm">
                <thead className="bg-gray-50 text-xs font-medium uppercase tracking-wide text-gray-500">
                  <tr>
                    <th className="px-6 py-3 text-left">Product</th>
                    <th className="px-6 py-3 text-left">Category</th>
                    <th className="px-6 py-3 text-right">Qty Sold</th>
                    <th className="px-6 py-3 text-right">Revenue</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-gray-100">
                  {data.topProducts.map((p, i) => (
                    <tr key={i} className="hover:bg-gray-50">
                      <td className="px-6 py-4 font-medium text-gray-900">{p.productName}</td>
                      <td className="px-6 py-4">
                        <span className="rounded-full bg-gray-100 px-2.5 py-0.5 text-xs font-medium text-gray-600">
                          {p.category}
                        </span>
                      </td>
                      <td className="px-6 py-4 text-right text-gray-600">{p.quantitySold}</td>
                      <td className="px-6 py-4 text-right font-semibold text-gray-900">
                        ${p.revenue.toLocaleString('en-AU', { maximumFractionDigits: 0 })}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </>
      )}
    </div>
  );
};

const PageLoader = () => (
  <div className="flex h-full items-center justify-center">
    <div className="h-10 w-10 animate-spin rounded-full border-4 border-brand-500 border-t-transparent" />
  </div>
);

const ErrorBanner = ({ message }: { message: string }) => (
  <div className="mb-6 rounded-xl border border-red-200 bg-red-50 p-6 text-sm text-red-700">{message}</div>
);

export default ClerkDashboard;


import axiosClient from './axiosClient';

export const dashboardApi = {
  getPlatformOverview: () =>
    axiosClient.get('/dashboard/platform-overview').then((r) => r.data),

  getRegionalStats: (region?: string) =>
    axiosClient.get('/dashboard/regional-stats', { params: { region } }).then((r) => r.data),

  getStoreDashboard: (storeId: string) =>
    axiosClient.get(`/dashboard/store/${storeId}`).then((r) => r.data),

  getAccessibleStores: () =>
    axiosClient.get('/dashboard/stores').then((r) => r.data),
};


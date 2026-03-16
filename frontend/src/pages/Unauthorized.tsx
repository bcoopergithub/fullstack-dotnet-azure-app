import React from 'react';
import { useNavigate } from 'react-router-dom';

const Unauthorized: React.FC = () => {
  const navigate = useNavigate();
  return (
    <div className="flex h-full flex-col items-center justify-center gap-4 p-8 text-center">
      <div className="text-6xl">🔒</div>
      <h1 className="text-2xl font-bold text-gray-900">Access Denied</h1>
      <p className="max-w-sm text-gray-500">
        You don't have permission to view this page. Contact your administrator if you believe this is an error.
      </p>
      <button
        onClick={() => navigate(-1)}
        className="rounded-lg bg-brand-600 px-5 py-2 text-sm font-semibold text-white hover:bg-brand-700"
      >
        Go Back
      </button>
    </div>
  );
};

export default Unauthorized;


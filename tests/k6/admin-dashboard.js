import http from 'k6/http';
import { check, group } from 'k6';

const baseUrl = __ENV.BASE_URL;
const accessToken = __ENV.ACCESS_TOKEN;

http.setResponseCallback(http.expectedStatuses(200, 400, 401));

export const options = {
  scenarios: {
    dashboard_smoke: {
      executor: 'per-vu-iterations',
      vus: 1,
      iterations: 1,
      exec: 'getDashboard',
    },
    invalid_range_smoke: {
      executor: 'per-vu-iterations',
      vus: 1,
      iterations: 1,
      exec: 'getDashboardWithInvalidRange',
    },
    unauthorized_smoke: {
      executor: 'per-vu-iterations',
      vus: 1,
      iterations: 1,
      exec: 'getDashboardWithoutToken',
    },
    dashboard_load: {
      executor: 'ramping-vus',
      startVUs: 1,
      stages: [
        { duration: '10s', target: 5 },
        { duration: '20s', target: 10 },
        { duration: '5s', target: 0 },
      ],
      exec: 'getDashboard',
    },
  },
  thresholds: {
    http_req_failed: ['rate<0.01'],
    http_req_duration: ['p(95)<500'],
    checks: ['rate>0.99'],
  },
};

function requestDashboard(token, months, expectedStatus, label) {
  if (!baseUrl) {
    throw new Error('Set BASE_URL to the running Web API URL.');
  }

  if (expectedStatus !== 401 && !token) {
    throw new Error('Set ACCESS_TOKEN to an admin bearer token.');
  }

  const headers = token ? { Authorization: `Bearer ${token}` } : {};
  const response = http.get(
    `${baseUrl}/api/AdminDashboard?months=${months}&recentOrders=5`,
    { headers },
  );

  check(response, {
    [`${label} returns HTTP ${expectedStatus}`]: (result) =>
      result.status === expectedStatus,
  });

  if (expectedStatus === 200) {
    const data = response.json('data');
    check(data, {
      'dashboard has summary and chart data': (result) =>
        result
        && typeof result.totalProducts === 'number'
        && Array.isArray(result.monthlyRevenue)
        && Array.isArray(result.bestSellingProducts)
        && Array.isArray(result.recentOrders),
    });
  }
}

export function getDashboard() {
  group('Admin dashboard', () => {
    requestDashboard(accessToken, 6, 200, 'authorized dashboard');
  });
}

export function getDashboardWithInvalidRange() {
  group('Admin dashboard validation', () => {
    requestDashboard(accessToken, 25, 400, 'invalid chart range');
  });
}

export function getDashboardWithoutToken() {
  group('Admin dashboard authorization', () => {
    requestDashboard('', 6, 401, 'unauthorized dashboard');
  });
}

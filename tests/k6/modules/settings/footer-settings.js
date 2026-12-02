import http from 'k6/http';
import { check, group, sleep } from 'k6';

const baseUrl = (__ENV.BASE_URL || 'http://localhost:5086').replace(/\/$/, '');

export const options = {
  scenarios: {
    smoke: {
      executor: 'constant-vus',
      vus: 1,
      duration: '15s',
      gracefulStop: '2s',
    },
    load: {
      executor: 'ramping-vus',
      startTime: '15s',
      startVUs: 1,
      stages: [
        { duration: '15s', target: 5 },
        { duration: '15s', target: 10 },
        { duration: '10s', target: 0 },
      ],
      gracefulStop: '2s',
    },
  },
  thresholds: {
    http_req_failed: ['rate<0.01'],
    http_req_duration: ['p(95)<1000'],
  },
};

export default function () {
  group('public footer settings', () => {
    const response = http.get(`${baseUrl}/api/Settings/Footer`, {
      headers: { Accept: 'application/json' },
    });

    check(response, {
      'public footer returns success': (r) => r.status === 200,
      'public footer contains settings data': (r) => {
        try {
          const body = r.json();
          return body.statusCode === 200
            && Array.isArray(body.data.quickLinks)
            && Array.isArray(body.data.socialNetworks)
            && body.data.quickLinks.every((link) => link.isActive)
            && body.data.socialNetworks.every((network) => network.isActive);
        } catch {
          return false;
        }
      },
    });
  });

  group('admin footer settings requires authentication', () => {
    const response = http.get(`${baseUrl}/api/Settings/Admin/Footer`, {
    });

    check(response, {
      'admin endpoint rejects anonymous request': (r) => r.status === 401,
    });
  });

  sleep(1);
}

import http from 'k6/http';
import { check, group, sleep } from 'k6';

const baseUrl = (__ENV.BASE_URL || 'http://localhost:5086').replace(/\/$/, '');

http.setResponseCallback(http.expectedStatuses(200, 401));

export const options = {
  scenarios: {
    smoke: {
      executor: 'constant-vus',
      vus: 1,
      duration: '10s',
      gracefulStop: '2s',
    },
    load: {
      executor: 'ramping-vus',
      startTime: '10s',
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
  group('public general settings', () => {
    const response = http.get(`${baseUrl}/api/Settings/General`, {
      headers: { Accept: 'application/json' },
    });

    check(response, {
      'public general settings returns success': (r) => r.status === 200,
      'public response contains site identity fields': (r) => {
        try {
          const body = r.json();
          return body.statusCode === 200
            && typeof body.data.siteTitle === 'string'
            && typeof body.data.description === 'string'
            && (body.data.logoAddress === null || typeof body.data.logoAddress === 'string');
        } catch {
          return false;
        }
      },
    });
  });

  group('admin general settings requires authentication', () => {
    const response = http.get(`${baseUrl}/api/Settings/Admin/General`, {
      headers: { Accept: 'application/json' },
    });

    check(response, {
      'admin general settings rejects anonymous request': (r) => r.status === 401,
    });
  });

  sleep(1);
}

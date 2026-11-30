import http from 'k6/http';
import { check, group, sleep } from 'k6';

const baseUrl = (__ENV.BASE_URL || 'http://localhost:5086').replace(/\/$/, '');
const productId = __ENV.PRODUCT_ID || '1';
const missingProductId = __ENV.MISSING_PRODUCT_ID || '999999';
const sessionId = __ENV.SESSION_ID || '11111111-2222-4333-8444-555555555555';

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
  group('guest product favorites', () => {
    group('add favorite', () => {
      const response = http.put(
        `${baseUrl}/api/Product/${productId}/favorite/session/${sessionId}`,
        null,
        { headers: { Accept: 'application/json' } },
      );

      check(response, {
        'add returns success': (r) => r.status === 200,
      });
    });

    group('add duplicate favorite', () => {
      const response = http.put(
        `${baseUrl}/api/Product/${productId}/favorite/session/${sessionId}`,
        null,
        { headers: { Accept: 'application/json' } },
      );

      check(response, {
        'duplicate add is idempotent': (r) => r.status === 200,
      });
    });

    group('get favorites', () => {
      const response = http.get(
        `${baseUrl}/api/Product/favorites/session/${sessionId}`,
        { headers: { Accept: 'application/json' } },
      );

      check(response, {
        'get returns success': (r) => r.status === 200,
        'get returns API response': (r) => {
          try {
            const body = r.json();
            return body.statusCode === 200 && Array.isArray(body.data);
          } catch {
            return false;
          }
        },
      });
    });

    group('remove favorite', () => {
      const response = http.del(
        `${baseUrl}/api/Product/${productId}/favorite/session/${sessionId}`,
        null,
        { headers: { Accept: 'application/json' } },
      );

      check(response, {
        'remove returns success': (r) => r.status === 200,
      });
    });

    group('remove missing favorite', () => {
      const response = http.del(
        `${baseUrl}/api/Product/${missingProductId}/favorite/session/${sessionId}`,
        null,
        { headers: { Accept: 'application/json' } },
      );

      check(response, {
        'removing missing favorite is idempotent': (r) => r.status === 200,
      });
    });
  });

  sleep(1);
}

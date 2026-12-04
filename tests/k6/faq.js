import http from 'k6/http';
import { check, group } from 'k6';

const baseUrl = __ENV.BASE_URL;

http.setResponseCallback(http.expectedStatuses(200, 401, 403));

export const options = {
  scenarios: {
    public_faq_smoke: {
      executor: 'per-vu-iterations',
      vus: 1,
      iterations: 1,
      exec: 'getFaqs',
    },
    admin_authorization_smoke: {
      executor: 'per-vu-iterations',
      vus: 1,
      iterations: 1,
      exec: 'checkAdminAuthorization',
    },
    public_faq_load: {
      executor: 'ramping-vus',
      startVUs: 1,
      startTime: '2s',
      stages: [
        { duration: '10s', target: 5 },
        { duration: '20s', target: 10 },
        { duration: '5s', target: 0 },
      ],
      exec: 'getFaqs',
    },
  },
  thresholds: {
    http_req_failed: ['rate<0.01'],
    http_req_duration: ['p(95)<500'],
    checks: ['rate>0.99'],
  },
};

function requireBaseUrl() {
  if (!baseUrl) {
    throw new Error('Set BASE_URL to the running Web API URL.');
  }
}

export function getFaqs() {
  requireBaseUrl();

  group('Public FAQ list', () => {
    const response = http.get(`${baseUrl}/api/Faq`);
    check(response, {
      'FAQ list returns HTTP 200': (result) => result.status === 200,
    });
  });
}

export function checkAdminAuthorization() {
  requireBaseUrl();

  group('Admin FAQ authorization', () => {
    const response = http.post(
      `${baseUrl}/api/Faq/Admin`,
      JSON.stringify({ question: 'k6 test', answer: 'k6 test' }),
      { headers: { 'Content-Type': 'application/json' } },
    );
    check(response, {
      'FAQ write requires authentication': (result) =>
        result.status === 401 || result.status === 403,
    });
  });
}

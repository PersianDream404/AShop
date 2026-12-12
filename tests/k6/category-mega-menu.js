import http from 'k6/http';
import { check, group } from 'k6';

const baseUrl = __ENV.BASE_URL;

export const options = {
  scenarios: {
    mega_menu_smoke: {
      executor: 'per-vu-iterations',
      vus: 1,
      iterations: 1,
      exec: 'getMegaMenu',
    },
    mega_menu_load: {
      executor: 'ramping-vus',
      startVUs: 1,
      stages: [
        { duration: '10s', target: 5 },
        { duration: '20s', target: 10 },
        { duration: '5s', target: 0 },
      ],
      exec: 'getMegaMenu',
    },
  },
  thresholds: {
    http_req_failed: ['rate<0.01'],
    http_req_duration: ['p(95)<500'],
    checks: ['rate>0.99'],
  },
};

export function getMegaMenu() {
  if (!baseUrl) {
    throw new Error('Set BASE_URL to the running Web API URL.');
  }

  group('Public category mega menu', () => {
    const response = http.get(`${baseUrl}/api/Category/MegaMenu`);
    check(response, {
      'mega menu returns HTTP 200': (result) => result.status === 200,
    });

    if (response.status === 200) {
      const categories = response.json('data');
      check(categories, {
        'mega menu returns parent categories and one child level': (result) =>
          Array.isArray(result)
          && result.every(category =>
            Array.isArray(category.children)
            && category.children.every(child => !('children' in child))),
      });
    }
  });
}

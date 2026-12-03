import http from 'k6/http';
import { check, group, sleep } from 'k6';

const baseUrl = (__ENV.BASE_URL || 'http://localhost:5086').replace(/\/$/, '');
const missingSlug = __ENV.MISSING_ARTICLE_SLUG || 'article-that-does-not-exist';
const accessToken = __ENV.ACCESS_TOKEN;
const categoryId = Number(__ENV.ARTICLE_CATEGORY_ID || 0);

http.setResponseCallback(http.expectedStatuses(200, 400, 401, 404));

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
  group('public articles', () => {
    const response = http.get(`${baseUrl}/api/Articles?pageNumber=1&pageSize=50`, {
      headers: { Accept: 'application/json' },
    });

    check(response, {
      'public article list returns success': (r) => r.status === 200,
      'public article list returns paged data': (r) => {
        try {
          const body = r.json();
          return body.statusCode === 200
            && Array.isArray(body.data.list)
            && body.data.list.every((article) => article.isPublish);
        } catch {
          return false;
        }
      },
    });
  });

  group('missing article slug', () => {
    const response = http.get(`${baseUrl}/api/Articles/${missingSlug}`, {
      headers: { Accept: 'application/json' },
    });

    check(response, {
      'missing public article returns not found': (r) => r.status === 404,
    });
  });

  group('admin articles requires authentication', () => {
    const response = http.get(`${baseUrl}/api/Articles/Admin`, {
      headers: { Accept: 'application/json' },
    });

    check(response, {
      'admin list rejects anonymous request': (r) => r.status === 401,
    });
  });

  if (accessToken) {
    const adminHeaders = {
      Accept: 'application/json',
      'Content-Type': 'application/json',
      Authorization: `Bearer ${accessToken}`,
    };

    group('admin article validation', () => {
      const response = http.post(
        `${baseUrl}/api/Articles/Admin`,
        JSON.stringify({}),
        { headers: adminHeaders },
      );

      check(response, {
        'invalid article is rejected': (r) => r.status === 400,
      });
    });

    if (categoryId > 0) {
      const slug = `k6-article-${__VU}-${__ITER}`;
      const payload = {
        title: 'k6 article',
        slug,
        shortDescription: 'k6 article short description',
        content: 'k6 article content',
        imageUrl: null,
        categoryIds: [categoryId],
        publishedAt: null,
        isPublish: false,
        authorName: 'k6',
      };

      group('admin article create duplicate and cleanup', () => {
        const created = http.post(
          `${baseUrl}/api/Articles/Admin`,
          JSON.stringify(payload),
          { headers: adminHeaders },
        );
        let articleId;

        check(created, {
          'valid article is created': (r) => {
            try {
              const body = r.json();
              articleId = body.data;
              return r.status === 200 && body.statusCode === 200 && articleId > 0;
            } catch {
              return false;
            }
          },
        });

        if (articleId) {
          const duplicate = http.post(
            `${baseUrl}/api/Articles/Admin`,
            JSON.stringify(payload),
            { headers: adminHeaders },
          );
          check(duplicate, {
            'duplicate slug is rejected': (r) => r.status === 400,
          });

          const removed = http.del(
            `${baseUrl}/api/Articles/Admin/${articleId}`,
            null,
            { headers: adminHeaders },
          );
          check(removed, {
            'test article is removed': (r) => r.status === 200,
          });
        }
      });
    }
  }

  sleep(1);
}

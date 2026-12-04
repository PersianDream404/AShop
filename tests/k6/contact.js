import http from 'k6/http';
import { check, group } from 'k6';

const baseUrl = __ENV.BASE_URL;

http.setResponseCallback(http.expectedStatuses(200, 400));

export const options = {
  scenarios: {
    valid_submission_smoke: {
      executor: 'per-vu-iterations',
      vus: 1,
      iterations: 1,
      exec: 'submitValidContact',
    },
    validation_failure_smoke: {
      executor: 'per-vu-iterations',
      vus: 1,
      iterations: 1,
      exec: 'submitInvalidContact',
    },
    contact_load: {
      executor: 'ramping-vus',
      startVUs: 1,
      startTime: '2s',
      stages: [
        { duration: '10s', target: 5 },
        { duration: '20s', target: 10 },
        { duration: '5s', target: 0 },
      ],
      exec: 'submitValidContact',
    },
  },
  thresholds: {
    http_req_failed: ['rate<0.01'],
    http_req_duration: ['p(95)<500'],
    checks: ['rate>0.99'],
  },
};

function postContact(payload, expectedStatus, label) {
  if (!baseUrl) {
    throw new Error('Set BASE_URL to the running Web API URL.');
  }

  const response = http.post(
    `${baseUrl}/api/Contact`,
    JSON.stringify(payload),
    { headers: { 'Content-Type': 'application/json' } },
  );

  check(response, {
    [`${label} returns HTTP ${expectedStatus}`]: (result) =>
      result.status === expectedStatus,
  });
}

export function submitValidContact() {
  group('Contact form submission', () => {
    postContact(
      {
        fullName: __ENV.CONTACT_FULL_NAME || 'k6 Test',
        phoneNumber: __ENV.CONTACT_PHONE_NUMBER || '09120000000',
        message: `k6 contact test ${__VU}-${__ITER}`,
        subject: Number(__ENV.CONTACT_SUBJECT || 1),
      },
      200,
      'valid contact',
    );
  });
}

export function submitInvalidContact() {
  group('Contact validation', () => {
    postContact({}, 400, 'invalid contact');
  });
}

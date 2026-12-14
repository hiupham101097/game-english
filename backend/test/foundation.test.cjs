const assert = require('node:assert/strict');
const { randomBytes, randomUUID } = require('node:crypto');
const { after, before, test } = require('node:test');
const { Pool } = require('pg');
const { migrate } = require('../dist/database/migrate');
const { createApp } = require('../dist/main');

let database;
let schema;
let app;
let baseUrl;

before(async () => {
  assert.ok(process.env.DATABASE_URL, 'Point DATABASE_URL at a local PostgreSQL database for the integration tests');
  const url = new URL(process.env.DATABASE_URL);
  database = new Pool({ connectionString: url.toString(), connectionTimeoutMillis: 3000 });
  schema = 'test_' + randomUUID().replaceAll('-', '');
  await database.query(`CREATE SCHEMA ${schema}`);
  url.searchParams.set('options', `-csearch_path=${schema}`);
  process.env.DATABASE_URL = url.toString();
  process.env.JWT_SECRET = randomBytes(32).toString('hex');
  process.env.SWAGGER_ENABLED = 'true';
  app = await createApp();
  await app.listen(0, '127.0.0.1');
  baseUrl = (await app.getUrl()) + '/api/v1';
});

after(async () => {
  try {
    if (app) await app.close();
    if (database && schema) await database.query(`DROP SCHEMA IF EXISTS ${schema} CASCADE`);
  } finally {
    if (database) await database.end();
  }
});

async function request(path, { body, token } = {}) {
  const headers = {};
  if (body) headers['content-type'] = 'application/json';
  if (token) headers.authorization = 'Bearer ' + token;
  const response = await fetch(baseUrl + path, {
    method: body ? 'POST' : 'GET',
    headers,
    body: body && JSON.stringify(body),
  });
  return { status: response.status, data: await response.json() };
}

test('readiness reflects pending migrations and concurrent migration runs are repeatable', async () => {
  const pending = await request('/health');
  assert.equal(pending.status, 503);
  assert.equal(pending.data.code, 'SERVICE_UNAVAILABLE');
  assert.ok(pending.data.traceId);

  await Promise.all([migrate(), migrate()]);
  const health = await request('/health');
  assert.deepEqual(health, { status: 200, data: { status: 'ok', database: 'up' } });
  const statusResponse = await fetch(baseUrl + '/health');
  assert.equal(statusResponse.headers.get('cache-control'), 'no-store');
  await statusResponse.body.cancel();

  const swagger = await request('/docs-json');
  assert.equal(swagger.status, 200);
  assert.ok(swagger.data.paths['/api/v1/users/me']);
});

test('registration validates input and the bearer token grants access only to its own profile', async () => {
  await migrate();
  const credentials = { email: ' Mira@Example.Test ', password: 'example-test-password' };
  const registration = { ...credentials, displayName: ' Mira ' };

  const invalid = await request('/auth/register', {
    body: { ...registration, displayName: ' ', password: 'short', role: 'admin' },
  });
  assert.equal(invalid.status, 400);
  assert.equal(invalid.data.code, 'BAD_REQUEST');
  assert.ok(invalid.data.details.length >= 3);

  const competingRegistrations = await Promise.all([
    request('/auth/register', { body: registration }),
    request('/auth/register', { body: registration }),
  ]);
  assert.deepEqual(competingRegistrations.map((result) => result.status).sort(), [201, 409]);
  const { data: account } = competingRegistrations.find((result) => result.status === 201);
  assert.deepEqual(account, { id: account.id, email: 'mira@example.test', displayName: 'Mira' });
  assert.equal((await request('/users/me')).status, 401);
  assert.equal((await request('/users/me', { token: 'invalid' })).status, 401);
  assert.equal((await request('/auth/login', {
    body: { ...credentials, password: 'wrong-test-password' },
  })).status, 401);

  const login = await request('/auth/login', { body: credentials });
  assert.equal(login.status, 200);
  assert.equal(login.data.expiresIn, 900);

  const another = await request('/auth/register', {
    body: { ...registration, email: 'theo@example.test', displayName: 'Theo' },
  });
  assert.equal(another.status, 201);
  assert.deepEqual(await request('/users/me', { token: login.data.accessToken }), {
    status: 200,
    data: account,
  });
});

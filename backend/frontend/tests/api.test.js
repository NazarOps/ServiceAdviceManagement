import { afterEach, test } from 'node:test';
import assert from 'node:assert/strict';
import { api, setSession } from '../src/lib/api.js';

const originalFetch = globalThis.fetch;
afterEach(() => {
  globalThis.fetch = originalFetch;
  setSession(null, () => {});
});
test('bearer is sent in a header and never in the request URL', async () => {
  setSession('demo-token', () => {});
  globalThis.fetch = async (url, options) => {
    assert.equal(url, '/api/advice');
    assert.equal(options.headers.Authorization, 'Bearer demo-token');
    return new Response(JSON.stringify({ items: [] }), { status: 200 });
  };
  assert.deepEqual(await api('/advice'), { items: [] });
});
test('expired authentication ends the session and exposes the HTTP status', async () => {
  let expired = false;
  setSession('expired-demo-token', () => {
    expired = true;
  });
  globalThis.fetch = async () => new Response('{}', { status: 401 });
  await assert.rejects(api('/advice'), (error) => error.status === 401);
  assert.equal(expired, true);
});
test('server field errors reach the form unchanged', async () => {
  globalThis.fetch = async () =>
    new Response(
      JSON.stringify({
        title: 'Kontrollera formuläret.',
        errors: { title: ['Rubrik krävs.'] },
      }),
      { status: 400 },
    );
  await assert.rejects(
    api('/advice', { method: 'POST', body: '{}' }),
    (error) => {
      assert.equal(error.message, 'Kontrollera formuläret.');
      assert.deepEqual(error.errors, { title: ['Rubrik krävs.'] });
      return true;
    },
  );
});

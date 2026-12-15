import { setTimeout as delay } from 'node:timers/promises';

export async function geminiResponse(input, {
  apiKey, model, schema, instructions, label, request = fetch,
}) {
  const url = `https://generativelanguage.googleapis.com/v1beta/models/${encodeURIComponent(model)}:generateContent`;
  const config = {
    method: 'POST',
    redirect: 'error',
    headers: { 'Content-Type': 'application/json', 'x-goog-api-key': apiKey },
    body: JSON.stringify({
      systemInstruction: { parts: [{ text: instructions }] },
      contents: [{ role: 'user', parts: [{ text: JSON.stringify(input) }] }],
      generationConfig: {
        responseMimeType: 'application/json',
        responseJsonSchema: schema,
        maxOutputTokens: 4096,
      },
    }),
  };
  const signal = AbortSignal.timeout(60_000);
  let response = await request(url, { ...config, signal });
  for (const backoff of [750, 1500]) {
    if (response.status !== 503) break;
    await response.body?.cancel();
    await delay(backoff, undefined, { signal });
    response = await request(url, { ...config, signal });
  }
  if (!response.ok) throw new Error(`Gemini ${label} failed (HTTP ${response.status}).`);

  const result = await response.json();
  const candidate = result.candidates?.[0];
  if (candidate?.finishReason !== 'STOP') throw new Error(`Gemini did not complete the ${label}.`);

  const output = candidate.content?.parts?.filter((part) => !part.thought)
    .map((part) => part.text).join('');
  if (!output) throw new Error(`Gemini returned no ${label}.`);
  return JSON.parse(output);
}

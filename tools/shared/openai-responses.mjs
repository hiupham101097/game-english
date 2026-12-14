export async function structuredResponse(input, {
  apiKey, model, name, schema, instructions, label, request = fetch,
}) {
  if (!apiKey) throw new Error(`Set OPENAI_API_KEY before running ${label}.`);
  const response = await request('https://api.openai.com/v1/responses', {
    method: 'POST',
    redirect: 'error',
    signal: AbortSignal.timeout(60_000),
    headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${apiKey}` },
    body: JSON.stringify({
      model,
      store: false,
      instructions,
      input: JSON.stringify(input),
      reasoning: { effort: 'low' },
      max_output_tokens: 2000,
      text: { format: { type: 'json_schema', name, strict: true, schema } },
    }),
  });
  if (!response.ok) throw new Error(`OpenAI ${label} failed (HTTP ${response.status}).`);

  const result = await response.json();
  if (result.status !== 'completed') throw new Error(`OpenAI did not complete the ${label}.`);
  const content = (result.output ?? []).filter((item) => item.type === 'message').flatMap((item) => item.content);
  if (content.some((part) => part.type === 'refusal')) throw new Error(`OpenAI declined the ${label}.`);
  const output = content.find((part) => part.type === 'output_text');
  if (!output) throw new Error(`OpenAI returned no ${label}.`);

  return JSON.parse(output.text);
}

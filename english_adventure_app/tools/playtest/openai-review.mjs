const priorities = ['fix', 'improve', 'verify'];
const schema = {
  type: 'object',
  additionalProperties: false,
  required: ['summary', 'findings'],
  properties: {
    summary: { type: 'string' },
    findings: {
      type: 'array',
      items: {
        type: 'object',
        additionalProperties: false,
        required: ['priority', 'evidenceIds', 'observation', 'suggestion', 'verification'],
        properties: {
          priority: { type: 'string', enum: priorities },
          evidenceIds: { type: 'array', items: { type: 'integer' } },
          observation: { type: 'string' },
          suggestion: { type: 'string' },
          verification: { type: 'string' },
        },
      },
    },
  },
};

const instructions = [
  'Bạn phân tích QA cho English Adventure World và viết tiếng Việt.',
  'Luồng mẫu là vào làng, di chuyển, đến gần Mira, gặp Mira và mở màn Learning giữ chỗ.',
  'Đầu vào là các mốc ghi được trong một phiên Unity Editor. Không có hình ảnh, thiết bị Android, lỗi Console hay cảm nhận người chơi.',
  'Không đặt chuẩn thời gian khi chưa có baseline. Không suy diễn nguyên nhân hoặc xác nhận lỗi chỉ vì một mốc không xuất hiện.',
  'Dùng fix cho sai lệch quan sát được, improve cho thử nghiệm cải thiện và verify cho giả thuyết cần kiểm chứng.',
  'Trả tối đa 5 mục. Trong mỗi mục, nêu quan sát, đề xuất nhỏ và cách kiểm chứng. Dẫn ít nhất một ID sự kiện có thật.',
  'Nếu bằng chứng ít hoặc bản ghi bị cắt, ghi rõ giới hạn trong summary. Có thể trả findings rỗng.',
].join(' ');

export async function reviewWithOpenAi(evidence, { apiKey, model, request = fetch }) {
  if (!apiKey) throw new Error('Set OPENAI_API_KEY before running AI review.');
  const response = await request('https://api.openai.com/v1/responses', {
    method: 'POST',
    redirect: 'error',
    signal: AbortSignal.timeout(60_000),
    headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${apiKey}` },
    body: JSON.stringify({
      model,
      store: false,
      instructions,
      input: JSON.stringify(evidence),
      reasoning: { effort: 'low' },
      max_output_tokens: 2000,
      text: { format: { type: 'json_schema', name: 'playtest_review', strict: true, schema } },
    }),
  });
  if (!response.ok) throw new Error(`OpenAI review failed (HTTP ${response.status}).`);

  const result = await response.json();
  if (result.status !== 'completed') throw new Error('OpenAI did not complete the playtest review.');
  const content = (result.output ?? []).filter((item) => item.type === 'message').flatMap((item) => item.content);
  if (content.some((part) => part.type === 'refusal')) throw new Error('OpenAI declined the playtest review.');
  const output = content.find((part) => part.type === 'output_text');
  if (!output) throw new Error('OpenAI returned no playtest review.');

  const review = JSON.parse(output.text);
  const availableIds = new Set(evidence.events.map((event) => event.id));
  if (!validReview(review, availableIds)) {
    throw new Error('OpenAI returned an invalid review or referenced events outside this playtest.');
  }
  return review;
}

function validReview(review, availableIds) {
  return nonEmpty(review?.summary) && Array.isArray(review.findings) && review.findings.length <= 5 &&
    review.findings.every((item) => item && priorities.includes(item.priority) &&
      nonEmpty(item.observation) && nonEmpty(item.suggestion) && nonEmpty(item.verification) &&
      Array.isArray(item.evidenceIds) && item.evidenceIds.length > 0 &&
      item.evidenceIds.every((id) => availableIds.has(id)));
}

function nonEmpty(value) {
  return typeof value === 'string' && value.trim().length > 0;
}

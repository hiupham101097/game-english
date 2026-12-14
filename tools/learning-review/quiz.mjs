export const skills = ['vocabulary', 'grammar', 'reading', 'listening'];
export const maxQuestions = 6;

export function validateDraftRequest(skill, topic, count) {
  if (!skills.includes(skill)) throw new Error(`Skill must be one of: ${skills.join(', ')}.`);
  if (!isText(topic, 160)) throw new Error('Topic must contain 1–160 characters.');
  if (!Number.isInteger(count) || count < 1 || count > maxQuestions) {
    throw new Error(`Count must be an integer from 1 to ${maxQuestions}.`);
  }
}

export function validateBank(bank) {
  if (bank?.version !== 1 || bank.level !== 'A1' || !['draft', 'reviewed'].includes(bank.status) ||
      !isText(bank.topic, 160) || !Array.isArray(bank.questions) ||
      bank.questions.length < 1 || bank.questions.length > maxQuestions) {
    throw new Error(`Expected an A1 bank with version 1 and 1–${maxQuestions} questions.`);
  }
  if (bank.status === 'reviewed' && !isText(bank.reviewer, 120)) {
    throw new Error('A reviewed bank must identify its human reviewer.');
  }

  const ids = new Set();
  const stems = new Set();
  for (const question of bank.questions) {
    if (!validQuestion(question) || ids.has(question.id)) {
      throw new Error(`Invalid question or duplicate ID: ${question?.id ?? 'missing'}.`);
    }

    const stem = comparable(question.prompt);
    if (stems.has(stem)) throw new Error(`Duplicate question prompt: ${question.id}.`);
    stems.add(stem);
    ids.add(question.id);
  }
  return bank;
}

export function scoreBank(bank, answers) {
  validateBank(bank);
  if (!answers || typeof answers !== 'object' || Array.isArray(answers)) {
    throw new Error('Answers must be an object mapping question IDs to option indexes or null.');
  }

  const questionsById = new Map(bank.questions.map((question) => [question.id, question]));
  for (const [id, selected] of Object.entries(answers)) {
    const question = questionsById.get(id);
    if (!question || (selected !== null && !isIndex(selected, question.options))) {
      throw new Error(`Unknown question or invalid answer: ${id}.`);
    }
  }

  const items = bank.questions.map((question) => {
    const selectedIndex = Object.hasOwn(answers, question.id) ? answers[question.id] : null;
    const outcome = selectedIndex === null ? 'unanswered' :
      selectedIndex === question.correctIndex ? 'correct' : 'incorrect';
    return { id: question.id, selectedIndex, outcome, correctIndex: question.correctIndex,
      explanation: question.explanation };
  });
  return {
    bankStatus: bank.status,
    provisional: bank.status !== 'reviewed',
    correct: items.filter((item) => item.outcome === 'correct').length,
    answered: items.filter((item) => item.outcome !== 'unanswered').length,
    total: items.length,
    items,
  };
}

export function isIndex(index, options) {
  return Number.isInteger(index) && index >= 0 && index < options.length;
}

export function isText(value, max) {
  return typeof value === 'string' && value.trim().length > 0 && value.length <= max;
}

function validQuestion(question) {
  return question && typeof question.id === 'string' && /^q[1-9]\d*$/.test(question.id) &&
    skills.includes(question.skill) && isText(question.objective, 200) &&
    isText(question.prompt, 500) && isText(question.explanation, 600) &&
    (question.skill === 'listening' ? isText(question.transcript, 500) : question.transcript === null) &&
    Array.isArray(question.options) && question.options.length >= 3 && question.options.length <= 4 &&
    question.options.every((option) => isText(option, 160)) &&
    new Set(question.options.map(comparable)).size === question.options.length &&
    isIndex(question.correctIndex, question.options);
}

function comparable(text) {
  return text.normalize('NFKC').trim().replace(/\s+/g, ' ').toLowerCase();
}

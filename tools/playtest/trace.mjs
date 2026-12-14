const actions = new Set([
  'BootstrapOpened', 'MenuOpened', 'VillageOpened', 'MovementInputStarted',
  'MiraInRange', 'MiraInteracted', 'LearningOpened',
]);

export function summarizeTrace(trace) {
  if (trace?.schemaVersion !== 1 || !Number.isSafeInteger(trace.durationMs) || trace.durationMs < 0 ||
      typeof trace.truncated !== 'boolean' || !Array.isArray(trace.events) ||
      trace.events.length === 0 || trace.events.length > 200) {
    throw new Error('Expected a version 1 playtest trace with 1–200 events.');
  }

  let previousTime = 0;
  const events = trace.events.map((event, index) => {
    if (!actions.has(event?.action) || !Number.isSafeInteger(event.elapsedMs) ||
        event.elapsedMs < previousTime || event.elapsedMs > trace.durationMs) {
      throw new Error(`Invalid playtest event at position ${index + 1}.`);
    }
    previousTime = event.elapsedMs;
    return { id: index + 1, action: event.action, elapsedMs: event.elapsedMs };
  });

  const visits = [];
  let currentVisit;
  for (const event of events) {
    if (event.action === 'VillageOpened') {
      currentVisit = { entryEventId: event.id, checkpoints: {} };
      visits.push(currentVisit);
    }
    if (!currentVisit || event.action === 'VillageOpened') continue;

    if (event.action === 'MenuOpened' || event.action === 'BootstrapOpened') {
      currentVisit = undefined;
      continue;
    }

    const entryTime = events[currentVisit.entryEventId - 1].elapsedMs;
    currentVisit.checkpoints[event.action] ??= { eventId: event.id, sinceEntryMs: event.elapsedMs - entryTime };
    if (event.action === 'LearningOpened') currentVisit = undefined;
  }

  return {
    source: 'Unity Editor instrumented session',
    durationMs: trace.durationMs,
    truncated: trace.truncated,
    visits,
    events,
  };
}

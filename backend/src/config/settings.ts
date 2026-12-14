export function databaseUrl(): string {
  const url = process.env.DATABASE_URL;
  if (!url || !['postgres:', 'postgresql:'].includes(new URL(url).protocol)) {
    throw new Error('DATABASE_URL must be a PostgreSQL connection string');
  }
  return url;
}

export function settings() {
  const jwtSecret = process.env.JWT_SECRET;
  if (!jwtSecret || Buffer.byteLength(jwtSecret) < 32) {
    throw new Error('JWT_SECRET must contain at least 32 bytes');
  }

  const port = Number(process.env.PORT ?? '3000');
  if (!Number.isInteger(port) || port < 1 || port > 65535) {
    throw new Error('PORT must be an integer from 1 to 65535');
  }

  return {
    jwtSecret,
    port,
    host: process.env.HOST || '127.0.0.1',
    swaggerEnabled: process.env.SWAGGER_ENABLED === 'true',
  };
}

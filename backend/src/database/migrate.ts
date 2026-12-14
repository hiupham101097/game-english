import { readFile } from 'node:fs/promises';
import { resolve } from 'node:path';
import { Pool } from 'pg';
import { databaseUrl } from '../config/settings';

const migrations = ['001_users.sql'];

export async function migrate() {
  const pool = new Pool({ connectionString: databaseUrl(), connectionTimeoutMillis: 3000 });
  try {
    const client = await pool.connect();
    try {
      await client.query('BEGIN');
      await client.query('SELECT pg_advisory_xact_lock(80191001)');
      await client.query(`
        CREATE TABLE IF NOT EXISTS schema_migrations (
          name TEXT PRIMARY KEY, applied_at TIMESTAMPTZ NOT NULL DEFAULT now()
        )
      `);

      for (const name of migrations) {
        const existing = await client.query('SELECT name FROM schema_migrations WHERE name = $1', [name]);
        if (existing.rowCount) continue;

        const sql = await readFile(resolve(__dirname, '../../migrations', name), 'utf8');
        await client.query(sql);
        await client.query('INSERT INTO schema_migrations (name) VALUES ($1)', [name]);
      }

      await client.query('COMMIT');
    } catch (error) {
      await client.query('ROLLBACK');
      throw error;
    } finally {
      client.release();
    }
  } finally {
    await pool.end();
  }
}

if (require.main === module) {
  migrate().catch((error: unknown) => {
    console.error('Migration failed', error instanceof Error ? error.message : error);
    process.exitCode = 1;
  });
}

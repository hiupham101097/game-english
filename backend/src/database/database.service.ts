import { Injectable, Logger, OnModuleDestroy } from '@nestjs/common';
import { Pool } from 'pg';
import { databaseUrl } from '../config/settings';

@Injectable()
export class Database implements OnModuleDestroy {
  readonly pool = new Pool({
    connectionString: databaseUrl(),
    connectionTimeoutMillis: 3000,
    statement_timeout: 3000,
  });
  private readonly logger = new Logger(Database.name);

  constructor() {
    this.pool.on('error', () => this.logger.warn('Idle PostgreSQL connection dropped'));
  }

  async onModuleDestroy() {
    await this.pool.end();
  }
}

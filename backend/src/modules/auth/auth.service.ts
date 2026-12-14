import { ConflictException, Injectable, UnauthorizedException } from '@nestjs/common';
import { JwtService } from '@nestjs/jwt';
import { randomBytes, randomUUID, scrypt, timingSafeEqual } from 'node:crypto';
import { promisify } from 'node:util';
import { Database } from '../../database/database.service';
import { CredentialsDto, RegisterDto } from './credentials.dto';

interface UserRow {
  id: string;
  email: string;
  displayName: string;
  passwordHash: string;
}

const userColumns = 'id, email, display_name AS "displayName"';
const deriveKey = promisify(scrypt);

@Injectable()
export class AuthService {
  constructor(private readonly database: Database, private readonly jwt: JwtService) {}

  async register(dto: RegisterDto) {
    const salt = randomBytes(16).toString('hex');
    const key = await deriveKey(dto.password, salt, 64) as Buffer;
    const result = await this.database.pool.query<Omit<UserRow, 'passwordHash'>>(
      `INSERT INTO users (id, email, password_hash, display_name) VALUES ($1, $2, $3, $4)
       ON CONFLICT (email) DO NOTHING RETURNING ${userColumns}`,
      [randomUUID(), dto.email, `${salt}:${key.toString('hex')}`, dto.displayName],
    );

    const user = result.rows[0];
    if (!user) throw new ConflictException('Email is already registered');
    return user;
  }

  async login(dto: CredentialsDto) {
    const result = await this.database.pool.query<UserRow>(
      `SELECT ${userColumns}, password_hash AS "passwordHash" FROM users WHERE email = $1`,
      [dto.email],
    );
    const user = result.rows[0];
    const stored = user?.passwordHash.split(':');
    const salt = stored?.[0] ?? '00000000000000000000000000000000';
    const expected = stored ? Buffer.from(stored[1], 'hex') : Buffer.alloc(64);
    const actual = await deriveKey(dto.password, salt, 64) as Buffer;
    if (!timingSafeEqual(actual, expected) || !user) {
      throw new UnauthorizedException('Invalid email or password');
    }
    return { accessToken: await this.jwt.signAsync({ sub: user.id }), expiresIn: 900 };
  }

  async profile(userId: string) {
    const result = await this.database.pool.query<Omit<UserRow, 'passwordHash'>>(
      `SELECT ${userColumns} FROM users WHERE id = $1`,
      [userId],
    );
    const user = result.rows[0];
    if (!user) throw new UnauthorizedException('Account is unavailable');
    return user;
  }
}

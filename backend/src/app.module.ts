import { Module } from '@nestjs/common';
import { JwtModule } from '@nestjs/jwt';
import { settings } from './config/settings';
import { Database } from './database/database.service';
import { AccessTokenGuard, AuthController, UsersController } from './modules/auth/auth.controller';
import { AuthService } from './modules/auth/auth.service';
import { HealthController } from './modules/health.controller';

const tokenScope = { issuer: 'english-adventure', audience: 'english-adventure-client' };

@Module({
  imports: [JwtModule.registerAsync({
    useFactory: () => ({
      secret: settings().jwtSecret,
      signOptions: { ...tokenScope, algorithm: 'HS256', expiresIn: 900 },
      verifyOptions: { ...tokenScope, algorithms: ['HS256'] },
    }),
  })],
  controllers: [HealthController, AuthController, UsersController],
  providers: [Database, AuthService, AccessTokenGuard],
})
export class AppModule {}

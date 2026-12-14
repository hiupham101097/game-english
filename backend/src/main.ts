import 'reflect-metadata';
import {
  ArgumentsHost, Catch, ExceptionFilter, HttpException, HttpStatus, Logger, ValidationPipe,
} from '@nestjs/common';
import { NestFactory } from '@nestjs/core';
import { DocumentBuilder, SwaggerModule } from '@nestjs/swagger';
import { randomUUID } from 'node:crypto';
import type { Response } from 'express';
import { AppModule } from './app.module';
import { settings } from './config/settings';

@Catch()
class ApiErrorFilter implements ExceptionFilter {
  private readonly logger = new Logger(ApiErrorFilter.name);

  catch(exception: unknown, host: ArgumentsHost) {
    const response = host.switchToHttp().getResponse<Response>();
    const traceId = randomUUID();
    if (!(exception instanceof HttpException)) {
      this.logger.error(`Unexpected API error (${traceId})`, exception instanceof Error ? exception.name : undefined);
      response.status(500).json({ code: 'INTERNAL_SERVER_ERROR', message: 'Unexpected API error', details: [], traceId });
      return;
    }
    const status = exception.getStatus();
    const body = exception.getResponse();
    const message = typeof body === 'object' && 'message' in body ? body.message : exception.message;
    response.status(status).json({
      code: HttpStatus[status] ?? 'HTTP_ERROR',
      message: Array.isArray(message) ? 'Request validation failed' : message,
      details: Array.isArray(message) ? message : [],
      traceId,
    });
  }
}

export async function createApp() {
  const config = settings();
  const app = await NestFactory.create(AppModule, { abortOnError: false });
  app.setGlobalPrefix('api/v1');
  app.useGlobalPipes(new ValidationPipe({ whitelist: true, forbidNonWhitelisted: true, transform: true }));
  app.useGlobalFilters(new ApiErrorFilter());
  if (config.swaggerEnabled) {
    const metadata = new DocumentBuilder()
      .setTitle('English Adventure World API')
      .setVersion('1.0')
      .addBearerAuth()
      .build();
    SwaggerModule.setup('api/v1/docs', app, () => SwaggerModule.createDocument(app, metadata));
  }
  return app;
}

async function main() {
  const { port, host } = settings();
  const app = await createApp();
  app.enableShutdownHooks();
  await app.listen(port, host);
}

if (require.main === module) {
  main().catch((error: unknown) => {
    console.error('API startup failed', error instanceof Error ? error.message : error);
    process.exitCode = 1;
  });
}

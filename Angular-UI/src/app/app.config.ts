import { ApplicationConfig } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { routes } from './app.routes';
import { authInterceptor } from './services/auth.interceptor'; // Import it here

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(routes),
    // Register the interceptor right here!
    provideHttpClient(withInterceptors([authInterceptor])) 
  ]
};
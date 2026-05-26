import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { App } from './app/app';

// 1. Import the inject function from Vercel Analytics
import { inject } from '@vercel/analytics';

// 2. Initialize Vercel Analytics
inject();

bootstrapApplication(App, appConfig).catch((err) => console.error(err));

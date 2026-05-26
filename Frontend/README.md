# 🎨 HeavyLifting - Frontend SPA (Angular)

![Angular](https://img.shields.io/badge/Angular_17+-DD0031?style=for-the-badge&logo=angular&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-007ACC?style=for-the-badge&logo=typescript&logoColor=white)
![RxJS](https://img.shields.io/badge/RxJS-B7178C?style=for-the-badge&logo=reactivex&logoColor=white)
![Chart.js](https://img.shields.io/badge/Chart.js-FF6384?style=for-the-badge&logo=chartdotjs&logoColor=white)
![Vercel](https://img.shields.io/badge/Vercel_Deployed-000000?style=for-the-badge&logo=vercel&logoColor=white)

## 📖 Overview

This repository contains the Frontend client for the **HeavyLifting** platform. It is a modern, high-performance Single Page Application (SPA) built entirely with **Angular 17+** utilizing the latest features such as **Standalone Components**, advanced **RxJS** state management, and a highly customized **Dark Glassmorphism UI**.

## 🏗️ Technical Architecture & Highlights

### 1. Modern Angular Architecture
- **Standalone Components:** The application is entirely free of `NgModules`. Every component, directive, and pipe is standalone, promoting better tree-shaking, lazy loading, and a cleaner dependency graph.
- **Service-Oriented Design:** Business logic, state management, and API calls are strictly decoupled from the UI components and housed within modular single-ton services (`AuthService`, `ProfileService`, `AnalyticsService`).

### 2. State Management & RxJS
- Heavy utilization of **RxJS Observables** and operators to handle asynchronous data streams, specifically for dynamic dashboard rendering and real-time UI updates (e.g., instantly unlocking the Premium interface upon upgrade without page reloads).

### 3. Advanced Routing & Security
- **Route Guards:** Implementation of `CanActivate` guards to secure authenticated routes and prevent unauthorized access to trainee or coach-specific dashboards.
- **HTTP Interceptors:** Centralized `JwtInterceptor` automatically attaches the Bearer token to outgoing HTTP requests, ensuring secure communication with the backend API.

### 4. Dynamic Data Visualization
- Integrated **Chart.js** via `ng2-charts` to build responsive, real-time analytics dashboards. 
- Features custom-styled line charts for 30-day training volume tracking and bar charts for Personal Records (PRs), handling complex rendering lifecycles and Angular's Change Detection mechanism to prevent race conditions.

### 5. UI/UX & Design System
- **Custom Glassmorphism:** Developed a unique CSS architecture leveraging backdrop filters, translucent layered backgrounds, and neon accents to create a premium, deep-space aesthetic.
- **Reactive Forms:** Extensive use of Angular's `FormGroup` and `FormControl` for robust, synchronous client-side validation across Login, Registration, and Profile editing features.

## 🚀 Deployment & Edge Network Configuration

The application is deployed on **Vercel** with custom edge configurations to solve complex production environment challenges:

- **Vercel API Proxy (`vercel.json`):** Configured a secure reverse proxy to resolve Mixed Content errors (`ERR_CONNECTION_RESET`). The proxy intercepts secure `HTTPS` requests from the frontend and forwards them to the external `HTTP` backend API, completely bypassing browser CORS and mixed-content blockades.
- **Vercel Analytics:** Integrated `@vercel/analytics` directly into the `main.ts` bootstrap execution to monitor real-time user traffic, page views, and geographic distribution seamlessly.

## 🛠️ Local Setup & Development

The project uses `pnpm` for fast, disk-space-efficient package management.

1. **Install Dependencies:**
   ```bash
   pnpm install
### Configure Environment:
Update src/environments/environment.ts with your local backend URL if running the API locally:

```TypeScript
export const environment = {
  production: false,
  apiBaseUrl: 'http://localhost:<PORT>/api'
};
```
### Start the Development Server:

```Bash
ng serve
```
Navigate to http://localhost:4200/. The application will automatically reload if you change any of the source files.

### Production Build:

```Bash
ng build --configuration production
```
This compiles the application into an output directory (dist/), optimized for Vercel deployment.

## 👨‍💻 Author
Abdelrahman Abdelhalem

Software Engineer | Full-Stack Engineer
// ===== Base API Configuration =====
// Centralized API base URL constant used by all services.

import { environment } from '../../../environments/environment';

/**
 * Base API URL pointing to the ASP.NET Core backend.
 * Reads from the environment configuration for flexibility across dev/prod.
 */
export const API_BASE_URL = environment.apiBaseUrl;

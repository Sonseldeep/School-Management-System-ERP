import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

// Foundation-only connectivity check: proves Angular -> API (CORS + HttpClient)
// is wired correctly. Not a business feature -- this file goes away once real
// feature services (StudentApiService, etc.) exercise the same HttpClient path.
@Injectable({ providedIn: 'root' })
export class ApiHealthService {
  private readonly http = inject(HttpClient);

  checkHealth() {
    return this.http.get(`${environment.apiBaseUrl}/health`, { responseType: 'text' });
  }
}

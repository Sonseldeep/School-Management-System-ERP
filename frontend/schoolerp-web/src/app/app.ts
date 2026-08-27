import { Component, inject, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { ApiHealthService } from './core/http/api-health.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, MatCardModule, MatIconModule],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {
  private readonly apiHealth = inject(ApiHealthService);

  protected readonly title = signal('SchoolERP');
  protected readonly apiStatus = signal<'checking' | 'connected' | 'unreachable'>('checking');

  constructor() {
    this.apiHealth.checkHealth().subscribe({
      next: () => this.apiStatus.set('connected'),
      error: () => this.apiStatus.set('unreachable'),
    });
  }
}

import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { Session } from '../models';

@Injectable({ providedIn: 'root' })
export class AccountService {
  private http = inject(HttpClient);
  readonly session = signal<Session>({ name: null, isAdmin: false });
  async refresh() { this.session.set(await firstValueFrom(this.http.get<Session>('/api/Account/session'))); }
  register(email: string, password: string, userName: string) {
    return firstValueFrom(this.http.post('/api/Account/Register', { email, password, userName, displayName: userName }));
  }
  async login(email: string, password: string) {
    await firstValueFrom(this.http.post('/api/Account/Login', { email, password }));
    await this.refresh();
  }
  async logout() {
    await firstValueFrom(this.http.get('/api/Account/Logout'));
    this.session.set({ name: null, isAdmin: false });
  }
}

import { Injectable } from '@angular/core';
import { ApiService } from './api.service';

@Injectable({
  providedIn: 'root',
})
export class AuthService {

  constructor(private api: ApiService) {}

  login(payload: any) {
    return this.api.post('Auth/login', payload);
  }

  logout() {
    localStorage.clear();
  }
}
import { Injectable } from '@angular/core';

import { HttpClient } from '@angular/common/http';

import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import { LoginRequest } from '../models/login-request';

import { AuthResponse } from '../models/auth-response';

@Injectable({
providedIn:'root'
})

export class AuthService{

constructor(
private http:HttpClient
){}

login(
payload:LoginRequest
):Observable<AuthResponse>{

return this.http.post<AuthResponse>(
`${environment.apiUrl}/Auth/login`,
payload
);

}

}
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Implementation } from '../models/implementation';

@Injectable({
  providedIn: 'root'
})
export class ImplementationService {
  private apiUrl = 'http://localhost:5079/api/implementations';

  constructor(private http: HttpClient) { }

  getImplementations(): Observable<Implementation[]> {
    return this.http.get<Implementation[]>(this.apiUrl);
  }

  getImplementation(id: string): Observable<Implementation> {
    return this.http.get<Implementation>(`${this.apiUrl}/${id}`);
  }

  createImplementation(implementation: Partial<Implementation>): Observable<Implementation> {
    return this.http.post<Implementation>(this.apiUrl, implementation);
  }

  updateImplementation(id: string, implementation: Partial<Implementation>): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, implementation);
  }

  advanceStage(id: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${id}/advance`, {});
  }

  regressStage(id: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${id}/regress`, {});
  }

  chat(id: string, message: string): Observable<{ response: string }> {
    return this.http.post<{ response: string }>(`${this.apiUrl}/${id}/chat`, { message });
  }
}

import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface LabResult {
  id?: number;
  sampleName: string;
  phLevel: number;
  labLocation: string;
  validationStatus: string;
}

export interface WeatherData {
  location: string;
  temperature: number;
  condition: string;
}
export interface WeatherData {
  location: string;
  temperature: number;
  condition: string;
}


@Injectable({
  providedIn: 'root'
})
export class LabAnalyticsService {
  private http = inject(HttpClient);
  
  // Ensure this port matches your .NET backend's HTTPS port
  private baseUrl = 'https://localhost:7076/api/LabResults'; 

  getLabResults(): Observable<LabResult[]> {
    return this.http.get<LabResult[]>(this.baseUrl);
  }

  updateStatus(id: number, status: string): Observable<void> {
    // Calling your PUT endpoint mapped to the SQL Stored Procedure
    return this.http.put<void>(`${this.baseUrl}/${id}`, { validationStatus: status });
  }

  getEnvironment(location: string): Observable<WeatherData> {
    // Calling your GET endpoint for the external Open-Meteo API
    return this.http.get<WeatherData>(`${this.baseUrl}/environment/${location}`);
  }

  // --- Extra endpoints supporting your UI's Add/Delete buttons ---
  createLabResult(result: LabResult): Observable<LabResult> {
    return this.http.post<LabResult>(this.baseUrl, result);
  }

downloadPdfReport(id: number): Observable<Blob> {
    // Correct: baseUrl already contains 'LabResults', so just add '/{id}/pdf'
    return this.http.get(`${this.baseUrl}/${id}/pdf`, {
      responseType: 'blob' 
    });
  }

  deleteLabResult(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { catchError, Observable, throwError } from 'rxjs';
import { Salao } from '../models/salao';
import { Result } from '../models/result';

@Injectable({
  providedIn: 'root'
})
export class SalaoService {
  baseUrl = environment.apiUrl + 'v1/saloes';

constructor(private http: HttpClient) { }

public getSaloes() : Observable<Salao[]>{
    return this.http
      .get<Salao[]>(this.baseUrl);
} 

public getSalaoById(id: number): Observable<Salao> {
  return this.http
      .get<Salao>(`${this.baseUrl}/${id}`);
}

public deleteSalao(id: number): Observable<void> {
    return this.http
        .delete<void>(`${this.baseUrl}/${id}`)
        .pipe(
          catchError((error: HttpErrorResponse) => {
            if(error.status === 400){
              return throwError(()=>error.error);
            }

            return throwError(() => ({
              message: 'Erro inesperado ao excluir o salão.'
            }));
          })
        );
}

public createSalao(salao: Salao): Observable<Result> {
  return this.http
      .post<Result>(this.baseUrl, salao);
}

public updateSalao(id: number, salao: Salao): Observable<Result>{
  return this.http
      .put<Result>(`${this.baseUrl}/${id}`, salao);
}

}

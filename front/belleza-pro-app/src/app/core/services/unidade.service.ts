import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { catchError, Observable, throwError } from 'rxjs';
import { Unidade } from '../models/unidade';
import { Result } from '../models/result';

@Injectable({
  providedIn: 'root'
})
export class UnidadeService {
 baseUrl = environment.apiUrl + 'v1/unidades';

constructor(private http: HttpClient) { }

public getUnidades() : Observable<Unidade[]> {
  return this.http
      .get<Unidade[]>(this.baseUrl);
}

public getUnidadeById(id: number): Observable<Unidade> {
  return this.http
      .get<Unidade>(`${this.baseUrl}/${id}`);
}

public deleteUnidade(id: number): Observable<void> {
  console.log(id);
  return this.http
        .delete<void>(`${this.baseUrl}/${id}`)
        .pipe(
          catchError((error: HttpErrorResponse) => {
            if(error.status === 400){
              return throwError(()=>error.error);
            }

            return throwError(() => ({
              message: 'Erro inesperado ao excluir a unidade.'
            }));
          })
        );
}

public createUnidade(unidade: Unidade): Observable<Result>{
  return this.http
      .post<Result>(this.baseUrl, unidade);
}

public updateUnidade(id: number, unidade: Unidade): Observable<Result>{
  return this.http
      .put<Result>(`${this.baseUrl}/${id}`, unidade);
}

}
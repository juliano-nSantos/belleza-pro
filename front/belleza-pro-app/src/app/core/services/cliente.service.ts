import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Cliente } from '../models/cliente';
import { catchError, Observable, throwError } from 'rxjs';
import { Result } from '../models/result';

@Injectable({
  providedIn: 'root'
})
export class ClienteService {
 baseUrl = environment.apiUrl + 'v1/clientes';

constructor(private http: HttpClient) { }

public getClientes() : Observable<Cliente[]> {
    return this.http
      .get<Cliente[]>(this.baseUrl);
}

public getClienteById(id: number): Observable<Cliente> {
  return this.http
      .get<Cliente>(`${this.baseUrl}/${id}`);
}

public deleteCliente(id: number): Observable<void> {
    return this.http
        .delete<void>(`${this.baseUrl}/${id}`)
        .pipe(
          catchError((error: HttpErrorResponse) => {
            if(error.status === 400){
              return throwError(()=>error.error);
            }

            return throwError(() => ({
              message: 'Erro inesperado ao excluir o cliente.'
            }));
          })
        );
}

public createCliente(cliente: Cliente): Observable<Result> {
  return this.http
      .post<Result>(this.baseUrl, cliente);
}

public updateCliente(id: number, cliente: Cliente): Observable<Result>{
  return this.http
      .put<Result>(`${this.baseUrl}/${id}`, cliente);
}
}


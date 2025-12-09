import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface NotaFiscalListagem {
  numeroNota: number,
  cliente: string,
  valorDecimal: number,
  valorFormatado: number,
  dataEmissao: Date,
  dataCadastro: Date,
}
export interface NotaFiscalCadastroRequest {
  numeroNota: number,
  cliente: string,
  valor: number,
  dataEmissao: Date,
}
export interface NotaFiscalCadastroResponse {
  sucesso: boolean,
  mensagemErro: string | null,
}

@Injectable({
  providedIn: 'root'
})

export class ApiService {
  private apiUrl = "https://localhost:7126/api"; // URL centralizada

  constructor(private http: HttpClient) { }

  listarNotas(): Observable<NotaFiscalListagem[]> {
    return this.http.get<NotaFiscalListagem[]>(`${this.apiUrl}/notas/`);
  }
  cadastrarNota(notaFiscal: NotaFiscalCadastroRequest): Observable<NotaFiscalCadastroResponse> {
    return this.http.post<NotaFiscalCadastroResponse>(`${this.apiUrl}/notas/`, notaFiscal);
  }

}

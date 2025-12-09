import { Component, OnInit } from '@angular/core';
import { ApiService, NotaFiscalListagem } from '../../service/api.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrl: './home.component.css'
})
export class HomeComponent implements OnInit {
  notasFiscais: NotaFiscalListagem[] = [];
  filtroCliente: string = '';
  erro: string = '';

  constructor(private apiService: ApiService, private router: Router) { }

  ngOnInit() {
    this.listarNotas();
  }

  listarNotas() {
    this.erro = '';
    this.apiService.listarNotas().subscribe({
      next: (response: NotaFiscalListagem[]) => {
        this.notasFiscais = response.sort((a, b) => a.valorDecimal - b.valorDecimal);
      },
      error: (error) => {
        this.notasFiscais = [];
        this.erro = error.message;
      }
    });
  }

  notasFiltradas(): NotaFiscalListagem[] {
    // Tem filtro?
    if (!this.filtroCliente || this.filtroCliente.trim() === '') {
      return this.notasFiscais;
    }
    // Filtra valores
    const termo = this.filtroCliente.toLowerCase().trim();
    return this.notasFiscais.filter(nota =>
      nota.cliente.toLowerCase().includes(termo)
    );
  }

  cadastrar() {
    this.router.navigate(['/cadastro']);
  }

}

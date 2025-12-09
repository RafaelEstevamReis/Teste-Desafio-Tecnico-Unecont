import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ApiService, NotaFiscalCadastroRequest, NotaFiscalCadastroResponse } from '../../service/api.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-cadastro',
  templateUrl: './cadastro.component.html',
  styleUrl: './cadastro.component.css'
})
export class CadastroComponent implements OnInit {
  notaForm: FormGroup;
  erro = '';

  constructor(private fb: FormBuilder, private apiService: ApiService, private router: Router) {
    this.notaForm = this.fb.group({
      nNF: ['', [Validators.required, Validators.pattern(/^[0-9]+$/)]],
      xNome: ['', [Validators.required, Validators.minLength(1)]],
      vNF: [0, [Validators.required, Validators.min(0.00)]],
      dtEmiss: ['', Validators.required]
    });
  }

  ngOnInit() {
    
  }

  cadastraNota() {
    if (this.notaForm.invalid) return;

    // Prepara Payload
    const dados = this.notaForm.getRawValue();
    const payload: NotaFiscalCadastroRequest = {
      numeroNota: Number(dados.nNF),
      valor: Number(dados.vNF),
      cliente: dados.xNome,
      dataEmissao: dados.dtEmiss,
    };
    // Envia dados
    this.apiService.cadastrarNota(payload).subscribe({
      next: (response: NotaFiscalCadastroResponse) => {
        if (response.sucesso) {
          this.router.navigate(['/home']);
        } else {
          this.erro = response.mensagemErro ?? 'Ocorreu um erro ao processar a nota';
        }
      },
      error: (error) => {
        this.erro = error.error.mensagemErro;
      }
    })

  }

}

import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgxMaskDirective } from 'ngx-mask';
import { Cliente } from '../../core/models/cliente';
import { Masks } from '../../shared/utils/mask';
import { Salao } from '../../core/models/salao';
import { ClienteService } from '../../core/services/cliente.service';
import { SalaoService } from '../../core/services/salao.service';
import { ToastrService } from 'ngx-toastr';
import * as bootstrap from 'bootstrap';
import { Result } from '../../core/models/result';

@Component({
  selector: 'app-clientes',
  templateUrl: './clientes.component.html',
  styleUrls: ['./clientes.component.css'],
  imports: [ReactiveFormsModule, CommonModule, NgxMaskDirective]
})
export class ClientesComponent implements OnInit {
 private modal!: bootstrap.Modal;
 clientes: Cliente[]=[];
 saloes: Salao[] = [];
 cliente: Cliente | null = null
 clienteForm!: FormGroup;
 editando = false;
 clienteSelecionadoId: number | null = null;
 Masks = Masks;
 
  constructor(private fb: FormBuilder,
    private clienteService: ClienteService,
    private salaoService: SalaoService,
    private toastr: ToastrService
  ) { }

  ngOnInit() {
    this.carregarClientes();
    this.validation();
  }

  ngAfterViewInit() {
      const modalElement = document.getElementById('clienteModal');
      if(modalElement) {
        this.modal = new bootstrap.Modal(modalElement);
      }
    }

  abrirModal(){
    this.carregarSaloes();
    this.modal.show();
  }

  public carregarSaloes(): void {
    this.salaoService
      .getSaloes()
      .subscribe({
          next: (saloesResp: Salao[]) => {
            this.saloes = saloesResp;
          },
          error: (error) => {
            this.toastr.error('Erro ao carregar salões', 'Erro');
          },
      });
  }

  public carregarClientes(): void {
    this.clienteService
      .getClientes()
      .subscribe({
          next: (clientesResp: Cliente[]) => {
            this.clientes = clientesResp;
          },
          error: (error) => {
            this.toastr.error('Erro ao carregar clientes', 'Erro');
          },
      });
  }

  editar(id: number) {
    this.editando = true;
    this.clienteSelecionadoId = id;
    
    this.clienteService
      .getClienteById(id)
      .subscribe({
        next: (clienteResp: Cliente) => {
          this.clienteForm.patchValue(clienteResp);
        },
        error: (error) => {
          this.toastr.error('Erro ao carregar cliente', 'Erro');
        },
      });

      this.abrirModal();
  }

  excluir(id: number){
    if(!confirm('Deseja realmente excluir este cliente?')) return;

    this.clienteService
      .deleteCliente(id)
      .subscribe({
        next: () => {
          this.toastr.success('Cliente excluído com sucesso', 'Sucesso');
          this.carregarClientes();
        },
        error: (error) => {
          if(error?.errors) {
            const mensagens=Object.values(error.errors)
            .flat()
            .join('\n');
            this.toastr.error(`${mensagens}`, 'Erro');
          } else {
            this.toastr.error('Erro ao excluir cliente', 'Erro');
          }
        }
      });

    this.carregarClientes();
  }

  salvar(){    
    if(this.clienteForm.invalid) return;
    
    if(this.editando && this.clienteSelecionadoId !== null){
      this.clienteService
        .updateCliente(this.clienteSelecionadoId, this.clienteForm.value)
        .subscribe({          
          next: (result: Result) => {
            if(result.isValid){
              this.toastr.success('Cliente atualizado com sucesso', 'Sucesso');
              this.carregarClientes();
            } else {
              this.toastr.error(result.errors?.join('\n') || 'Erro ao atualizar unidade', 'Erro');
            }            
          },
          error: (err) => {
            this.toastr.error(`${err.error.errors[0].errorMessage}`, 'Erro');
          }
        });
    } else {        
      this.clienteService
        .createCliente(this.clienteForm.value)
        .subscribe({
          next: (result: Result) => {            
            if(result.isValid){
              this.toastr.success('Cliente criado com sucesso', 'Sucesso');
              this.carregarClientes();
            } else{
              this.toastr.error(result.errors?.join('\n') || 'Erro ao criar cliente', 'Erro');
            }
          },
          error: (err) => {
            this.toastr.error(`${err.error.errors[0].errorMessage}`, 'Erro');
          }
        });
    }

    this.fecharModal();
    this.resetForm();
    this.carregarClientes();
  }

  resetForm(){
    this.editando = false;
    this.clienteForm.reset();
    this.clienteSelecionadoId = null;
    this.fecharModal();
  }

  fecharModal(){
    this.modal.hide();
  }

  public validation(): void {
    this.clienteForm = this.fb.group({
      nome: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
      celular: ['', [Validators.required, Validators.minLength(10), Validators.maxLength(15)]],
      email: ['', [Validators.required, Validators.email]],
      cpf: ['', [Validators.required, Validators.minLength(11), Validators.maxLength(11)]],
      dataNascimento: ['', [Validators.required]],
      salaoId: [null],
      nomeSalao: [null],
      ativo: [null],
      observacao: [null]
    });
  }

}

import { Component, OnInit } from '@angular/core';
import { Unidade } from '../../../core/models/unidade';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Masks } from '../../../shared/utils/mask';
import { UnidadeService } from '../../../core/services/unidade.service';
import { ToastrService } from 'ngx-toastr';
import * as bootstrap from 'bootstrap';
import { Result } from '../../../core/models/result';
import { CommonModule } from '@angular/common';
import { NgxMaskDirective } from 'ngx-mask';
import { Salao } from '../../../core/models/salao';
import { SalaoService } from '../../../core/services/salao.service';

@Component({
  selector: 'app-unidades',
  templateUrl: './unidades.component.html',
  styleUrls: ['./unidades.component.css'],
  imports: [ReactiveFormsModule, CommonModule, NgxMaskDirective]
})
export class UnidadesComponent implements OnInit {
 private modal!: bootstrap.Modal;
 unidades: Unidade[]=[];
 saloes: Salao[] = [];
 unidade: Unidade | null = null;
 unidadeForm!: FormGroup;
 editando = false
 unidadeSelecionadoId: number | null = null;
 Masks = Masks;

  constructor(private fb: FormBuilder,
    private unidadeService: UnidadeService,
    private salaoService: SalaoService,
    private toastr: ToastrService
  ) { }

  ngOnInit() {
    this.carregarUnidades();
    this.validation();
  }

  ngAfterViewInit() {
    const modalElement = document.getElementById('unidadeModal');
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

  public carregarUnidades(): void {
    this.unidadeService
      .getUnidades()
      .subscribe({
          next: (unidadesResp: Unidade[]) => {
            this.unidades = unidadesResp;
          },
          error: (error) => {
            this.toastr.error('Erro ao carregar unidades', 'Erro');
          },
      });
  }

  editar(id: number){
    this.editando = true;
    this.unidadeSelecionadoId = id;

    this.unidadeService
    .getUnidadeById(id)
    .subscribe({
      next: (unidadeResp: Unidade) => {
         this.unidadeForm.patchValue(unidadeResp);        
      },
      error: (error) => {
        this.toastr.error('Erro ao carregar unidade', 'Erro');
      }
    });
    
    this.abrirModal();
  }

  excluir(id: number){
    if(!confirm('Tem certeza que deseja excluir esta unidade?')) return;

    
    this.unidadeService
    .deleteUnidade(id)
    .subscribe({
      next: () => {
        this.toastr.success('Unidade excluída com sucesso', 'Sucesso');
        this.carregarUnidades();
      },
      error: (error) => {
        if(error?.errors) {
            const mensagens=Object.values(error.errors)
            .flat()
            .join('\n');
            this.toastr.error(`${mensagens}`, 'Erro');
          } else {
          }
      }
    });

    this.carregarUnidades();
  }

  salvar(){
    if(this.unidadeForm.invalid) return;

    if(this.editando && this.unidadeSelecionadoId !== null){
      this.unidadeService
      .updateUnidade(this.unidadeSelecionadoId, this.unidadeForm.value)
      .subscribe({
        next: (result: Result)=> {
          if(result.isValid){
            this.toastr.success('Unidade atualizada com sucesso', 'Sucesso');
            this.carregarUnidades();
          } else{
            this.toastr.error(result.errors?.join('\n') || 'Erro ao atualizar unidade', 'Erro');
          }
        },
        error: (err) => {
          this.toastr.error(`${err.error.errors[0].errorMessage}`, 'Erro');
        }
      });
    } else {
      this.unidadeService
      .createUnidade(this.unidadeForm.value)
      .subscribe({
        next: (result: Result) => {
          if(result.isValid){
            this.toastr.success('Unidade criada com sucesso', 'Sucesso');
            this.carregarUnidades();
          } else {
            this.toastr.error(result.errors?.join('\n') || 'Erro ao criar unidade', 'Erro');
          }
        },
        error: (err) => {
          this.toastr.error(`${err.error.errors[0].errorMessage}`, 'Erro');
        }
      });
    }

    this.fecharModal();
    this.resetForm();
    this.carregarUnidades();
  }

  resetForm(){
    this.editando = false;
    this.unidadeForm.reset();
    this.unidadeSelecionadoId = null;
    this.fecharModal();
  }

  fecharModal(){
    this.modal.hide();
  }

  public validation(): void {
    this.unidadeForm = this.fb.group({
      nome: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100) ]],
      nomeSalao:[null],
      salaoId:[null],
      enderecoId:[null],
      ativo:[null],
      logradouro: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(200)]],
      numero: ['', [Validators.maxLength(10)]],
      complemento: ['', [Validators.maxLength(100)]],
      bairro: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100)]],
      cidade: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100)]],
      uf: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(2)]],
      cep: ['', [Validators.required, Validators.minLength(8), Validators.maxLength(15)]]
    })
  }
    
}

import { Component, OnInit } from '@angular/core';
import { Salao } from '../../../core/models/salao';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { SalaoService } from '../../../core/services/salao.service';
import { Result } from '../../../core/models/result';
import { CommonModule } from '@angular/common';
import * as bootstrap from 'bootstrap';
import { ToastrService } from 'ngx-toastr';
import { NgxMaskDirective } from 'ngx-mask';
import { Masks } from '../../../shared/utils/mask';

@Component({
  selector: 'app-saloes',
  templateUrl: './saloes.component.html',
  styleUrls: ['./saloes.component.css'],
  imports: [ReactiveFormsModule, CommonModule, NgxMaskDirective]
})
export class SaloesComponent implements OnInit {
  private modal!: bootstrap.Modal;
  saloes: Salao[]=[];
  salao: Salao | null = null;
  salaoForm!: FormGroup;
  editando = false;
  salaoSelecionadoId: number | null = null;
  Masks = Masks;  

  constructor(private fb: FormBuilder, 
    private salaoService: SalaoService, 
    private toastr: ToastrService) { }
  
  ngOnInit() {
    // this.spinnerService.show();
    this.carregarSaloes();
    this.validation();    
  }

  ngAfterViewInit() {
    const modalElement = document.getElementById('salaoModal');
    if(modalElement) {
      this.modal = new bootstrap.Modal(modalElement);
    }
  }
  
  abrirModal(){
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
            // this.spinnerService.hide();
            this.toastr.error('Erro ao carregar salões', 'Erro');
          },
          complete:()=>{} //this.spinnerService.hide()
      });
  }

  editar(id: number) {
    //this.spinnerService.show();
    this.editando = true;
    this.salaoSelecionadoId = id;
    
    this.salaoService
      .getSalaoById(id)
      .subscribe({
        next: (salaoResp: Salao) => {
          this.salaoForm.patchValue(salaoResp);
        },
        error: (error) => {
          //this.spinnerService.hide();
          this.toastr.error('Erro ao carregar salão', 'Erro');
        },
        complete:()=>{} //this.spinnerService.hide()
      });

      this.abrirModal();
  }
  
  excluir(id: number){
    if(!confirm('Deseja realmente excluir este salão?')) return;

    //this.spinnerService.show();
    this.salaoService
      .deleteSalao(id)
      .subscribe({
        next: () => {
          this.toastr.success('Sucesso ao excluir o salão', 'Sucesso');
          this.carregarSaloes();
        },
        error: (error) => {
          if(error?.errors) {
            const mensagens=Object.values(error.errors)
            .flat()
            .join('\n');
            this.toastr.error(`${mensagens}`, 'Erro');
          } else {
          }
        },
        complete:() =>{}
      });

      this.carregarSaloes();
  }

  salvar() {
    if(this.salaoForm.invalid) return;    

    if(this.editando && this.salaoSelecionadoId !== null){
      this.salaoService
        .updateSalao(this.salaoSelecionadoId, this.salaoForm.value)
        .subscribe({
          next: (result: Result) => {
            if(result.isValid){
              this.toastr.success('Sucesso ao atualizar o salão', 'Sucesso');
              this.carregarSaloes();
            }else {              
              this.toastr.error(result?.errors[0].errorMessage, 'Erro');
            }
          },
          error: (err) => {            
            this.toastr.error(`${err.error.errors[0].errorMessage}`, 'Erro');
          }
        });
    } else {
      this.salaoService
        .createSalao(this.salaoForm.value)
        .subscribe({
          next: (result: Result) => {            
            if(result.isValid) {
              this.toastr.success('Sucesso ao cadastrar o salão', 'Sucesso');
              this.carregarSaloes();
            } else {              
              this.toastr.error(result?.errors[0].errorMessage, 'Erro');
            }
          },
          error: (err) => {            
            this.toastr.error(`${err.error.errors[0].errorMessage}`, 'Erro');
          },
          complete:()=> {} 
        });
    }

    this.fecharModal();
    this.resetForm();
    this.carregarSaloes();
  }

  resetForm() {
    this.editando = false;
    this.salaoForm.reset();
    this.salaoSelecionadoId = null;
    this.fecharModal();
  }

  fecharModal() {
      this.modal.hide();
    // const modalElement = document.getElementById('salaoModal');
    // if(modalElement) {
    //   const modalInstance = bootstrap.Modal.getInstance(modalElement)
    //     || new bootstrap.Modal(modalElement);

    //     modalInstance.hide();
    // }
  }

  public validation(): void {
    this.salaoForm = this.fb.group({
      nome: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100)]],
      nomeFantasia: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100)]],
      cnpj: ['', [Validators.required, Validators.minLength(14), Validators.maxLength(14)]],
      email: ['', [Validators.required, Validators.email]],
      telefone: ['', [Validators.required, Validators.minLength(10), Validators.maxLength(11)]],
      ativo: [null]
    })
  }

}

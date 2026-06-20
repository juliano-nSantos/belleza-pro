import { Routes } from '@angular/router';

export const routes: Routes = [
    {
        path: '',
        redirectTo: 'saloes',
        pathMatch: 'full'
    } ,
   {
        path: 'saloes',
        loadComponent: () =>
            import('./features/saloes/saloes/saloes.component')
        .then(m => m.SaloesComponent)
   },
   {
        path: 'unidades',
        loadComponent: () =>
            import('./features/saloes/unidades/unidades.component')
        .then(m=> m.UnidadesComponent)
   },
   {
        path: 'clientes',
        loadComponent: () =>
            import('./features/clientes/clientes.component')
        .then(m => m.ClientesComponent)
   },
   {
    path: '**',
    redirectTo: 'saloes'
   }
];

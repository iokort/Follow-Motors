import { Routes } from '@angular/router';
import { LoginComponent } from './features/autenticacion/login/login.component';
import { InicioComponent } from './features/autenticacion/inicio/inicio.component';
import { EstructuraComponent } from './features/navegacion/estructura/estructura.component';
import { guardCliente } from './core/guards/cliente.guard';
import { guardSesion, guardInicio } from './core/guards/sesion.guard';
import { guardRegistro } from './core/guards/registro.guard';
import { guardMecanico } from './core/guards/mecanico.guard';
import { guardReportes } from './core/guards/reportes.guard';
import { guardGerente } from './core/guards/gerente.guard';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'login' },
  { path: 'login', component: LoginComponent },
  { path: 'cliente', canActivate: [guardCliente], loadComponent: () =>
    import('./features/cliente/vistas/panel-cliente.component').then(m => m.PanelClienteComponent) },
  {
    path: '', component: EstructuraComponent, canActivate: [guardSesion], canActivateChild: [guardSesion], children: [
      { path: 'inicio', component: InicioComponent, canActivate: [guardInicio] },
      { path: 'registro', loadComponent: () =>
        import('./features/registro/vistas/registro.component').then(m => m.RegistroComponent),
        canActivate: [guardRegistro] },
      {path:'clientes',canActivate:[guardGerente],data:{permisos:['clientes.editar','motocicletas.ver']},loadComponent:()=>import('./features/clientes/vistas/directorio.component').then(m=>m.DirectorioComponent)},
      {path:'mecanico',canActivate:[guardMecanico],loadComponent:()=>import('./features/taller/vistas/taller.component').then(m=>m.TallerComponent)},
      {path:'mis-estadisticas',canActivate:[guardMecanico],loadComponent:()=>import('./features/reportes/vistas/reportes.component').then(m=>m.ReportesComponent)},
      {path:'estadisticas',canActivate:[guardReportes],data:{rol:'GERENTE'},loadComponent:()=>import('./features/reportes/vistas/reportes.component').then(m=>m.ReportesComponent)},
      {path:'director',canActivate:[guardReportes],data:{rol:'DIRECTOR'},loadComponent:()=>import('./features/reportes/vistas/reportes.component').then(m=>m.ReportesComponent)},
      {path:'validaciones',canActivate:[guardGerente],data:{permisos:['trabajos.validar','trabajos.evaluar_atraso','trabajos.ver']},loadComponent:()=>import('./features/taller/vistas/taller.component').then(m=>m.TallerComponent)},
      {path:'agenda',canActivate:[guardGerente],data:{permisos:['agenda.ver']},loadComponent:()=>import('./features/agenda/vistas/agenda.component').then(m=>m.AgendaComponent)}
    ]
  },
  { path: '**', redirectTo: 'login' }
];

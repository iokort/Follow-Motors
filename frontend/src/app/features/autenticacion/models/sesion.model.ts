// La base V4 usa CHAR(36) para usuarios.id; JSON serializa el UUID como string.
export interface Sesion {
  id: string;
  nombre: string;
  correo: string;
  roles: string[];
  permisos: string[];
}

export interface Credenciales {
  correo: string;
  contrasena: string;
}

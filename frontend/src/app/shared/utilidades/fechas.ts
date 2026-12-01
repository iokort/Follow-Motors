// Sin depender de la zona horaria del navegador para sumar meses calendario.
export function fechaMesesDespues(fechaIso: string, meses: number): string {
  const partes = /^([0-9]{4})-([0-9]{2})-([0-9]{2})$/.exec(fechaIso);
  if (!partes) return '';
  const anio = Number(partes[1]);
  const mes = Number(partes[2]);
  const dia = Number(partes[3]);
  // Rechazar fechas imposibles antes de sumar meses (p. ej. 2026-02-31).
  if (anio < 1950 || mes < 1 || mes > 12 || dia < 1 || dia > 31) return '';
  const fechaOriginal = new Date(Date.UTC(anio, mes - 1, dia));
  if (fechaOriginal.getUTCFullYear() !== anio ||
      fechaOriginal.getUTCMonth() + 1 !== mes || fechaOriginal.getUTCDate() !== dia) return '';
  const primerDia = new Date(Date.UTC(anio, mes - 1 + meses, 1));
  const finDelMes = new Date(Date.UTC(primerDia.getUTCFullYear(), primerDia.getUTCMonth() + 1, 0)).getUTCDate();
  primerDia.setUTCDate(Math.min(dia, finDelMes));
  return primerDia.toISOString().slice(0, 10);
}

export function hoyEnAgencia(): string {
  const partes = new Intl.DateTimeFormat('en-US', {
    timeZone: 'America/Mexico_City', year: 'numeric', month: '2-digit', day: '2-digit'
  }).formatToParts(new Date());
  const valor = (tipo: string) => partes.find(parte => parte.type === tipo)?.value ?? '';
  return `${valor('year')}-${valor('month')}-${valor('day')}`;
}

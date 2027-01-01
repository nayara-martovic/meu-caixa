/** Converte uma data `yyyy-MM-dd` da API em `Date`, no fuso do computador. */
export function parseIsoDate(value: string): Date {
  const [year, month, day] = value.split('-').map(Number);

  return new Date(year, month - 1, day);
}

/** Converte a data escolhida na tela para o formato `yyyy-MM-dd` da API. */
export function toIsoDate(date: Date): string {
  const year = String(date.getFullYear()).padStart(4, '0');
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');

  return `${year}-${month}-${day}`;
}

/** Converte um mês `yyyy-MM` da API no primeiro dia dele. */
export function parseIsoMonth(value: string): Date {
  return parseIsoDate(`${value}-01`);
}

/** Converte a data escolhida na tela para o mês `yyyy-MM` da API. */
export function toIsoMonth(date: Date): string {
  return toIsoDate(date).slice(0, 7);
}

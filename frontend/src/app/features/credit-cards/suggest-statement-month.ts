import { CreditCard } from '@shared/models/credit-card';

/**
 * Sugere o mês em que vence a fatura de uma compra, no formato `yyyy-MM`.
 * A compra feita no dia do fechamento já entra na fatura seguinte.
 */
export function suggestStatementMonth(
  date: string,
  card: Pick<CreditCard, 'closingDay' | 'dueDay'>,
): string {
  const [year, month, day] = date.split('-').map(Number);
  const monthsUntilClosing = day < card.closingDay ? 0 : 1;
  const monthsUntilDue = card.dueDay > card.closingDay ? 0 : 1;
  const monthIndex = year * 12 + (month - 1) + monthsUntilClosing + monthsUntilDue;

  const dueYear = String(Math.floor(monthIndex / 12)).padStart(4, '0');
  const dueMonth = String((monthIndex % 12) + 1).padStart(2, '0');

  return `${dueYear}-${dueMonth}`;
}

import { suggestStatementMonth } from './suggest-statement-month';

describe('suggestStatementMonth', () => {
  it.each([
    ['2026-12-01', '2026-12'],
    ['2026-12-02', '2027-01'],
    ['2026-11-30', '2026-12'],
  ])('deve usar o vencimento no mesmo mês do fechamento: compra em %s', (date, expected) => {
    expect(suggestStatementMonth(date, { closingDay: 2, dueDay: 9 })).toBe(expected);
  });

  it.each([
    ['2026-12-10', '2027-01'],
    ['2026-12-25', '2027-02'],
  ])('deve usar o vencimento no mês depois do fechamento: compra em %s', (date, expected) => {
    expect(suggestStatementMonth(date, { closingDay: 25, dueDay: 5 })).toBe(expected);
  });
});

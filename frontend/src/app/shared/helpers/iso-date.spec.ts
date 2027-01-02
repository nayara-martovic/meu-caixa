import { parseIsoDate, parseIsoMonth, toIsoDate, toIsoMonth } from './iso-date';

describe('iso-date', () => {
  it('deve manter o mesmo dia ao converter da API e de volta', () => {
    const date = parseIsoDate('2026-12-02');

    expect([date.getFullYear(), date.getMonth(), date.getDate()]).toEqual([2026, 11, 2]);
    expect(toIsoDate(date)).toBe('2026-12-02');
  });

  it('deve manter o mesmo mês ao converter da API e de volta', () => {
    expect(toIsoDate(parseIsoMonth('2027-01'))).toBe('2027-01-01');
    expect(toIsoMonth(parseIsoMonth('2027-01'))).toBe('2027-01');
  });
});

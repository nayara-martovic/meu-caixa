import { parseId } from './parse-id';

describe('parseId', () => {
  it('deve converter um inteiro positivo', () => {
    expect(parseId('12')).toBe(12);
  });

  it.each([undefined, '', '0', '-1', '1.5', 'abc'])('deve rejeitar o valor "%s"', (value) => {
    expect(parseId(value)).toBeUndefined();
  });
});

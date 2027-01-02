import { FormControl, FormGroup } from '@angular/forms';
import {
  amountValidators,
  discountValidators,
  positiveIntegerValidators,
  requiredStringValidators,
} from './form-validators';

describe('requiredStringValidators', () => {
  it.each(['', '   '])('deve exigir um texto e rejeitar "%s"', (value) => {
    const control = new FormControl(value, requiredStringValidators());

    expect(control.hasError('required')).toBe(true);
  });

  it('deve limitar o tamanho só quando ele é informado', () => {
    expect(new FormControl('abcd', requiredStringValidators(3)).hasError('maxlength')).toBe(true);
    expect(new FormControl('abc', requiredStringValidators(3)).valid).toBe(true);
    expect(new FormControl('a'.repeat(1000), requiredStringValidators()).valid).toBe(true);
  });
});

describe('amountValidators', () => {
  it.each([0.01, 10, 19.99, 999_999_999_999.99])('deve aceitar o valor %s', (value) => {
    expect(new FormControl(value, amountValidators()).valid).toBe(true);
  });

  it.each([null, 0, -1, 1.999, 1_000_000_000_000])('deve rejeitar o valor %s', (value) => {
    expect(new FormControl(value, amountValidators()).valid).toBe(false);
  });

  it('deve usar o valor máximo informado', () => {
    expect(new FormControl(100, amountValidators(100)).valid).toBe(true);
    expect(new FormControl(100.01, amountValidators(100)).hasError('max')).toBe(true);
  });
});

describe('discountValidators', () => {
  function discount(value: number | null, originalAmount: number | null = 50): FormControl {
    const control = new FormControl(value, discountValidators());
    new FormGroup({ originalAmount: new FormControl(originalAmount), discount: control });
    control.updateValueAndValidity();

    return control;
  }

  it.each([null, 0, 49.99, 50])('deve aceitar o desconto %s em um valor de 50', (value) => {
    expect(discount(value).valid).toBe(true);
  });

  it.each([-1, 1.999, 50.01])('deve rejeitar o desconto %s em um valor de 50', (value) => {
    expect(discount(value).valid).toBe(false);
  });

  it('deve aceitar o desconto enquanto o valor original está vazio', () => {
    expect(discount(10, null).valid).toBe(true);
  });
});

describe('positiveIntegerValidators', () => {
  it('deve aceitar um inteiro positivo', () => {
    expect(new FormControl(1, positiveIntegerValidators()).valid).toBe(true);
  });

  it.each([null, 0, -1, 1.5])('deve rejeitar o valor %s', (value) => {
    expect(new FormControl(value, positiveIntegerValidators()).valid).toBe(false);
  });
});

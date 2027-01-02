import { FormControl } from '@angular/forms';
import { createWithInputs, field, fill, text } from '@shared/testing/test-utils';
import { NumberInput } from './number-input';

describe('NumberInput', () => {
  it('deve gravar um número, e não um texto, sem mostrar moeda', async () => {
    const control = new FormControl<number | null>(null);
    const fixture = await createWithInputs(NumberInput, {
      label: 'Parcela',
      name: 'installment',
      control,
      min: '1',
    });

    fill(fixture, 'installment', '3');

    expect(control.value).toBe(3);
    expect(field(fixture, 'installment').step).toBe('1');
    expect(field(fixture, 'installment').min).toBe('1');
    expect(text(fixture)).not.toContain('R$');
  });

  it('deve gravar null quando o campo fica vazio', async () => {
    const control = new FormControl<number | null>(3);
    const fixture = await createWithInputs(NumberInput, {
      label: 'Parcela',
      name: 'installment',
      control,
    });

    fill(fixture, 'installment', '');

    expect(control.value).toBeNull();
  });
});

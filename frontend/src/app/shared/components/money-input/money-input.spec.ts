import { FormControl } from '@angular/forms';
import { createWithInputs, field, fill, text } from '@shared/testing/test-utils';
import { MoneyInput } from './money-input';

describe('MoneyInput', () => {
  it('deve mostrar R$ e gravar o valor com centavos', async () => {
    const control = new FormControl<number | null>(null);
    const fixture = await createWithInputs(MoneyInput, { label: 'Valor', name: 'amount', control });

    fill(fixture, 'amount', '120.5');

    expect(control.value).toBe(120.5);
    expect(field(fixture, 'amount').step).toBe('0.01');
    expect(text(fixture)).toContain('R$');
  });

  it('deve aceitar outra moeda', async () => {
    const control = new FormControl<number | null>(null);
    const fixture = await createWithInputs(MoneyInput, {
      label: 'Valor',
      name: 'amount',
      control,
      prefix: 'US$',
    });

    expect(text(fixture)).toContain('US$');
  });
});

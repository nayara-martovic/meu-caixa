import { ComponentFixture } from '@angular/core/testing';
import { FormControl, Validators } from '@angular/forms';
import { createWithInputs, field, fill, settle, text } from '@shared/testing/test-utils';
import { MonthInput } from './month-input';

describe('MonthInput', () => {
  let control: FormControl<Date | null>;
  let fixture: ComponentFixture<MonthInput>;

  beforeEach(async () => {
    control = new FormControl<Date | null>(new Date(2027, 0, 1), Validators.required);
    fixture = await createWithInputs(MonthInput, { label: 'Mês', name: 'month', control });
  });

  it('deve mostrar e ler o mês como mês/ano', () => {
    expect(field(fixture, 'month').value).toBe('01/2027');

    fill(fixture, 'month', '05/2028');

    expect(control.value).toEqual(new Date(2028, 4, 1));
  });

  it('deve avisar quando o mês não existe', async () => {
    control.markAsTouched();
    fill(fixture, 'month', '13/2027');
    await settle(fixture);

    expect(text(fixture)).toContain('Use um mês válido, como 01/2027.');
  });

  it('deve usar a mensagem padrão nos outros erros', async () => {
    control.markAsTouched();
    fill(fixture, 'month', '');
    await settle(fixture);

    expect(text(fixture)).toContain('Preencha este campo.');
  });
});

import { ComponentFixture } from '@angular/core/testing';
import { FormControl } from '@angular/forms';
import { createWithInputs, field, fill, settle, text } from '@shared/testing/test-utils';
import { DateInput } from './date-input';

describe('DateInput', () => {
  let control: FormControl<Date | null>;
  let fixture: ComponentFixture<DateInput>;

  beforeEach(async () => {
    control = new FormControl<Date | null>(new Date(2026, 11, 2));
    fixture = await createWithInputs(DateInput, { label: 'Data', name: 'date', control });
  });

  it('deve mostrar e ler a data como dia/mês/ano', () => {
    expect(field(fixture, 'date').value).toBe('02/12/2026');

    fill(fixture, 'date', '03/04/2027');

    expect(control.value).toEqual(new Date(2027, 3, 3));
  });

  it('deve avisar quando a data não existe', async () => {
    control.markAsTouched();
    fill(fixture, 'date', '31/02/2026');
    await settle(fixture);

    expect(text(fixture)).toContain('Use uma data válida, como 31/12/2026.');
  });
});

import { FormControl } from '@angular/forms';
import { createWithInputs, select } from '@shared/testing/test-utils';
import { SelectInput } from './select-input';

const OPTIONS = [
  { id: 1, name: 'Nubank', description: 'Cartão principal' },
  { id: 2, name: 'Inter', description: 'Cartão reserva' },
];

describe('SelectInput', () => {
  it('deve listar os nomes e gravar o id da opção escolhida', async () => {
    const control = new FormControl<number | null>(null);
    const fixture = await createWithInputs(SelectInput, {
      label: 'Cartão',
      name: 'creditCardId',
      control,
      options: OPTIONS,
    });

    expect(await select(fixture, 'creditCardId', 'Inter')).toEqual(['Nubank', 'Inter']);
    expect(control.value).toBe(2);
  });

  it('deve usar outros campos para a chave e o texto', async () => {
    const control = new FormControl<string | null>(null);
    const fixture = await createWithInputs(SelectInput, {
      label: 'Cartão',
      name: 'creditCardId',
      control,
      options: OPTIONS,
      keyField: 'name',
      valueField: 'description',
    });

    await select(fixture, 'creditCardId', 'Cartão reserva');

    expect(control.value).toBe('Inter');
  });

  it('deve gravar null ao escolher a opção vazia', async () => {
    const control = new FormControl<number | null>(1);
    const fixture = await createWithInputs(SelectInput, {
      label: 'Cartão',
      name: 'creditCardId',
      control,
      options: OPTIONS,
      nullableOptionLabel: 'Nenhum',
    });

    expect(await select(fixture, 'creditCardId', 'Nenhum')).toEqual(['Nenhum', 'Nubank', 'Inter']);
    expect(control.value).toBeNull();
  });
});

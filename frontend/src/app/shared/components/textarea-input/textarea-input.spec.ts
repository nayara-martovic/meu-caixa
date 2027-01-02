import { FormControl } from '@angular/forms';
import { createWithInputs, field, fill } from '@shared/testing/test-utils';
import { TextareaInput } from './textarea-input';

describe('TextareaInput', () => {
  it('deve aceitar várias linhas e gravar no campo do formulário', async () => {
    const control = new FormControl('');
    const fixture = await createWithInputs(TextareaInput, {
      label: 'Observação',
      name: 'notes',
      control,
      rows: '4',
    });

    fill(fixture, 'notes', 'Linha 1\nLinha 2');

    expect(control.value).toBe('Linha 1\nLinha 2');
    expect(field(fixture, 'notes').getAttribute('rows')).toBe('4');
  });
});

import { ComponentFixture } from '@angular/core/testing';
import { FormControl } from '@angular/forms';
import { requiredStringValidators } from '@shared/helpers/form-validators';
import { createWithInputs, field, fill, settle, text, texts } from '@shared/testing/test-utils';
import { StringInput } from './string-input';

// O que vem do InputBase (label, dica e erro) é testado aqui e vale para todos os inputs.
describe('StringInput', () => {
  let control: FormControl<string | null>;
  let fixture: ComponentFixture<StringInput>;

  beforeEach(async () => {
    control = new FormControl('', requiredStringValidators(5));
    fixture = await createWithInputs(StringInput, {
      label: 'Descrição',
      name: 'description',
      control,
    });
  });

  it('deve gravar no campo do formulário o que foi digitado', () => {
    fill(fixture, 'description', 'Café');

    expect(control.value).toBe('Café');
  });

  it('deve mostrar o label', () => {
    expect(texts(fixture, 'mat-label')).toEqual(['Descrição']);
  });

  it('deve mostrar a dica só quando ela é informada', async () => {
    expect(texts(fixture, 'mat-hint')).toEqual([]);

    fixture.componentRef.setInput('hintMessage', 'Nome da loja');
    await settle(fixture);

    expect(texts(fixture, 'mat-hint')).toEqual(['Nome da loja']);
  });

  it('deve mostrar o erro só depois que a pessoa sai do campo', async () => {
    expect(text(fixture)).not.toContain('Preencha este campo.');

    field(fixture, 'description').dispatchEvent(new Event('blur'));
    await settle(fixture);

    expect(text(fixture)).toContain('Preencha este campo.');
  });

  it('deve trocar a mensagem quando o erro muda', async () => {
    control.markAsTouched();
    fill(fixture, 'description', 'Farmácia');
    await settle(fixture);

    expect(text(fixture)).toContain('Use até 5 caracteres.');
  });
});

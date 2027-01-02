import { HttpErrorResponse } from '@angular/common/http';
import { FormControl, FormGroup, ValidationErrors } from '@angular/forms';
import { ApiFieldError } from '@core/api-error';
import { applyApiErrors, getValidationMessage } from './form-error';

describe('getValidationMessage', () => {
  it.each<[ValidationErrors, string]>([
    [{ message: 'Use um número inteiro.' }, 'Use um número inteiro.'],
    [{ required: true }, 'Preencha este campo.'],
    [{ maxlength: { requiredLength: 120, actualLength: 130 } }, 'Use até 120 caracteres.'],
    [{ min: { min: 0.01, actual: 0 } }, 'O mínimo é 0,01.'],
    [{ outro: true }, 'Valor inválido.'],
  ])('deve transformar %o em "%s"', (errors, message) => {
    expect(getValidationMessage(errors)).toBe(message);
  });

  it('deve avisar que a data é inválida, e não que o campo está vazio', () => {
    const errors = { required: true, matDatepickerParse: { text: '31/02/2026' } };

    expect(getValidationMessage(errors)).toBe('Use uma data válida, como 31/12/2026.');
  });
});

describe('applyApiErrors', () => {
  let form: FormGroup;

  beforeEach(() => {
    form = new FormGroup({ categoryId: new FormControl('saude'), notes: new FormControl('') });
  });

  function apiError(errors?: ApiFieldError[]): HttpErrorResponse {
    return new HttpErrorResponse({
      status: 400,
      error: { message: 'Existem campos inválidos.', code: 'VALIDATION_ERROR', errors },
    });
  }

  it('deve colocar o erro no campo dele e não retornar mensagem', () => {
    const error = apiError([
      { field: 'categoryId', message: 'Categoria não encontrada.', code: 'NOT_FOUND' },
    ]);

    expect(applyApiErrors(form, error)).toBeNull();
    expect(form.get('categoryId')!.errors).toEqual({ message: 'Categoria não encontrada.' });
    expect(form.get('categoryId')!.touched).toBe(true);
    expect(form.get('notes')!.valid).toBe(true);
  });

  it('deve retornar a mensagem do erro que não pertence a nenhum campo', () => {
    const error = apiError([
      { field: 'categoryId', message: 'Categoria não encontrada.', code: 'NOT_FOUND' },
      { field: 'creditCardId', message: 'Cartão não encontrado.', code: 'NOT_FOUND' },
    ]);

    expect(applyApiErrors(form, error)).toBe('Cartão não encontrado.');
    expect(form.get('categoryId')!.invalid).toBe(true);
  });

  it('deve retornar a mensagem geral quando a API não cita campos', () => {
    expect(applyApiErrors(form, apiError())).toBe('Existem campos inválidos.');
    expect(form.valid).toBe(true);
  });

  it('deve avisar quando a API não responde', () => {
    const error = new HttpErrorResponse({ status: 0, error: new ProgressEvent('error') });

    expect(applyApiErrors(form, error)).toContain('Não foi possível acessar a API.');
  });
});

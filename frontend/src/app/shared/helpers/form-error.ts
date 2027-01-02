import { FormGroup, ValidationErrors } from '@angular/forms';
import { getApiErrorMessage, getApiFieldErrors } from '@core/api-error';

export function getValidationMessage(errors: ValidationErrors): string {
  if (errors['message']) {
    return errors['message'];
  }

  // Uma data mal digitada também conta como vazia, então vem antes do obrigatório.
  if (errors['matDatepickerParse']) {
    return 'Use uma data válida, como 31/12/2026.';
  }

  if (errors['required']) {
    return 'Preencha este campo.';
  }

  if (errors['maxlength']) {
    return `Use até ${errors['maxlength'].requiredLength} caracteres.`;
  }

  if (errors['min']) {
    return `O mínimo é ${errors['min'].min.toLocaleString('pt-BR')}.`;
  }

  return 'Valor inválido.';
}

/** Mostra cada erro da API no campo dele ou, se não houver campo, retorna a mensagem. */
export function applyApiErrors(form: FormGroup, error: unknown): string | null {
  const fieldErrors = getApiFieldErrors(error);
  const unknownErrors = fieldErrors.filter(({ field, message }) => {
    const control = form.get(field);
    control?.setErrors({ message });
    control?.markAsTouched();

    return !control;
  });

  if (fieldErrors.length === 0 || unknownErrors.length > 0) {
    return unknownErrors.at(0)?.message ?? getApiErrorMessage(error);
  }

  return null;
}

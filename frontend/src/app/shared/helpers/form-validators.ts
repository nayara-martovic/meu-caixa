import { AbstractControl, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';

const MAX_AMOUNT = 999_999_999_999.99;

export function requiredStringValidators(maxLength?: number): ValidatorFn[] {
  const validators = [Validators.required, notBlank];
  if (maxLength) {
    validators.push(Validators.maxLength(maxLength));
  }
  return validators;
}

export function amountValidators(maxAmount?: number): ValidatorFn[] {
  return [
    Validators.required,
    Validators.min(0.01),
    Validators.max(maxAmount ?? MAX_AMOUNT),
    twoDecimals,
  ];
}

export function discountValidators(): ValidatorFn[] {
  return [Validators.min(0), twoDecimals, notAboveOriginalAmount];
}

export function positiveIntegerValidators(): ValidatorFn[] {
  return [Validators.required, Validators.min(1), wholeNumber];
}

// Validadores Customizados

export function notBlank({ value }: AbstractControl<string>): ValidationErrors | null {
  return value && !value.trim() ? { required: true } : null;
}

export function twoDecimals({ value }: AbstractControl<number | null>): ValidationErrors | null {
  return value !== null && Number(value.toFixed(2)) !== value
    ? { message: 'Use até 2 casas decimais.' }
    : null;
}

export function wholeNumber({ value }: AbstractControl<number | null>): ValidationErrors | null {
  return value !== null && !Number.isInteger(value) ? { message: 'Use um número inteiro.' } : null;
}

export function notAboveOriginalAmount(
  control: AbstractControl<number | null>,
): ValidationErrors | null {
  const originalAmount: number | null = control.parent?.get('originalAmount')?.value ?? null;

  return originalAmount !== null && (control.value ?? 0) > originalAmount
    ? { message: 'O desconto não pode ser maior que o valor.' }
    : null;
}

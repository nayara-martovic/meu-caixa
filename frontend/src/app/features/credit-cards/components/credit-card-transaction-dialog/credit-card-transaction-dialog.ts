import { CurrencyPipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import {
  AbstractControl,
  NonNullableFormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { getApiErrorMessage, getApiFieldErrors } from '@core/api-error';
import { CreditCardApi } from '@shared/apis/credit-card-api';
import { RecurringExpenseApi } from '@shared/apis/recurring-expense-api';
import { MonthPicker } from '@shared/components/month-picker/month-picker';
import { provideDatePicker } from '@shared/helpers/date-picker';
import { parseIsoDate, parseIsoMonth, toIsoDate, toIsoMonth } from '@shared/helpers/iso-date';
import { Category } from '@shared/models/category';
import {
  CreditCard,
  CreditCardTransaction,
  CreditCardTransactionRequest,
} from '@shared/models/credit-card';
import { suggestStatementMonth } from '@features/credit-cards/suggest-statement-month';

export interface CreditCardTransactionDialogData {
  creditCard: CreditCard;
  categories: Category[];
  /** Transação a editar. Sem ela, o formulário cadastra uma nova. */
  transaction?: CreditCardTransaction;
  /** Mês da fatura de uma transação nova. Sem ele, o mês é sugerido pela data da compra. */
  statementMonth?: string;
}

const MAX_AMOUNT = 999_999_999_999.99;

@Component({
  selector: 'app-credit-card-transaction-dialog',
  imports: [
    CurrencyPipe,
    MatButtonModule,
    MatDatepickerModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MonthPicker,
    ReactiveFormsModule,
  ],
  providers: [provideDatePicker()],
  templateUrl: './credit-card-transaction-dialog.html',
})
export class CreditCardTransactionDialog {
  private readonly creditCardApi = inject(CreditCardApi);
  private readonly dialogRef =
    inject<MatDialogRef<CreditCardTransactionDialog, CreditCardTransaction | false>>(MatDialogRef);

  protected readonly data = inject<CreditCardTransactionDialogData>(MAT_DIALOG_DATA);
  private readonly transaction = this.data.transaction;
  private readonly initialMonth = this.transaction?.statementMonth ?? this.data.statementMonth;

  protected readonly title = this.transaction ? 'Editar transação' : 'Nova transação';

  protected readonly form = inject(NonNullableFormBuilder).group({
    description: [
      this.transaction?.description ?? '',
      [Validators.required, notBlank, Validators.maxLength(120)],
    ],
    categoryId: [this.transaction?.categoryId ?? '', Validators.required],
    date: [this.transaction ? parseIsoDate(this.transaction.date) : null, Validators.required],
    statementMonth: [
      this.initialMonth ? parseIsoMonth(this.initialMonth) : null,
      Validators.required,
    ],
    originalAmount: [
      this.transaction?.originalAmount ?? (null as number | null),
      [Validators.required, Validators.min(0.01), Validators.max(MAX_AMOUNT), twoDecimals],
    ],
    discount: [
      this.transaction?.discount ?? (null as number | null),
      [Validators.min(0), twoDecimals, notAboveOriginalAmount],
    ],
    recurringExpenseId: [this.transaction?.recurringExpenseId ?? null],
    occurrenceNumber: [
      {
        value: this.transaction?.occurrenceNumber ?? null,
        disabled: !this.transaction?.recurringExpenseId,
      },
      [Validators.required, Validators.min(1), wholeNumber],
    ],
    notes: [this.transaction?.notes ?? '', Validators.maxLength(500)],
  });

  private readonly formValue = toSignal(this.form.valueChanges, { initialValue: this.form.value });

  protected readonly finalAmount = computed(() => {
    const { originalAmount, discount } = this.formValue();

    return Math.max((originalAmount ?? 0) - (discount ?? 0), 0);
  });

  protected readonly recurringExpenses = inject(RecurringExpenseApi).list();

  /** Despesas ativas pagas no crédito, mais a que já está ligada à transação. */
  protected readonly recurringExpenseOptions = computed(() => {
    const expenses = this.recurringExpenses.hasValue() ? this.recurringExpenses.value() : [];

    return expenses.filter(
      (expense) =>
        (expense.isActive && expense.paymentMethod === 'Credit') ||
        expense.id === this.transaction?.recurringExpenseId,
    );
  });

  protected readonly isSaving = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  constructor() {
    const { date, statementMonth, originalAmount, discount, recurringExpenseId, occurrenceNumber } =
      this.form.controls;

    date.valueChanges.pipe(takeUntilDestroyed()).subscribe((value) => {
      if (value && !this.initialMonth && !statementMonth.dirty) {
        const month = suggestStatementMonth(toIsoDate(value), this.data.creditCard);
        statementMonth.setValue(parseIsoMonth(month));
      }
    });

    originalAmount.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe(() => discount.updateValueAndValidity());

    recurringExpenseId.valueChanges.pipe(takeUntilDestroyed()).subscribe((id) => {
      if (id === null) {
        occurrenceNumber.reset();
        occurrenceNumber.disable();
      } else {
        occurrenceNumber.enable();
      }
    });
  }

  /** Indica se fechar a janela agora perderia dados ou interromperia a gravação. */
  public hasPendingChanges(): boolean {
    return this.form.dirty || this.isSaving();
  }

  protected save(): void {
    if (this.isSaving()) {
      return;
    }

    this.errorMessage.set(null);

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);

    const cardId = this.data.creditCard.id;
    const request = this.buildRequest();
    const response = this.transaction
      ? this.creditCardApi.updateTransaction(cardId, this.transaction.id, request)
      : this.creditCardApi.createTransaction(cardId, request);

    response.subscribe({
      next: (transaction) => this.dialogRef.close(transaction),
      error: (error: unknown) => {
        this.isSaving.set(false);
        this.showErrors(error);
      },
    });
  }

  protected getErrorMessage(control: AbstractControl): string {
    const errors = control.errors ?? {};

    if (errors['message']) {
      return errors['message'];
    }

    // Uma data mal digitada também conta como vazia, então vem antes do obrigatório.
    if (errors['matDatepickerParse']) {
      return control === this.form.controls.statementMonth
        ? 'Use um mês válido, como 01/2027.'
        : 'Use uma data válida, como 31/12/2026.';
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

  private buildRequest(): CreditCardTransactionRequest {
    const value = this.form.getRawValue();

    return {
      ...value,
      description: value.description.trim(),
      // O formulário só é enviado com as datas e o valor preenchidos.
      date: toIsoDate(value.date!),
      statementMonth: toIsoMonth(value.statementMonth!),
      originalAmount: value.originalAmount!,
      discount: value.discount ?? 0,
      notes: value.notes.trim() || null,
    };
  }

  /** Mostra cada erro da API no campo dele ou, se não houver campo, no fim do formulário. */
  private showErrors(error: unknown): void {
    const fieldErrors = getApiFieldErrors(error);
    const unknownErrors = fieldErrors.filter(({ field, message }) => {
      const control = this.form.get(field);
      control?.setErrors({ message });
      control?.markAsTouched();

      return !control;
    });

    if (fieldErrors.length === 0 || unknownErrors.length > 0) {
      this.errorMessage.set(unknownErrors.at(0)?.message ?? getApiErrorMessage(error));
    }
  }
}

function notBlank({ value }: AbstractControl<string>): ValidationErrors | null {
  return value && !value.trim() ? { required: true } : null;
}

function twoDecimals({ value }: AbstractControl<number | null>): ValidationErrors | null {
  return value !== null && Number(value.toFixed(2)) !== value
    ? { message: 'Use até 2 casas decimais.' }
    : null;
}

function wholeNumber({ value }: AbstractControl<number | null>): ValidationErrors | null {
  return value !== null && !Number.isInteger(value) ? { message: 'Use um número inteiro.' } : null;
}

function notAboveOriginalAmount(control: AbstractControl<number | null>): ValidationErrors | null {
  const originalAmount: number | null = control.parent?.get('originalAmount')?.value ?? null;

  return originalAmount !== null && (control.value ?? 0) > originalAmount
    ? { message: 'O desconto não pode ser maior que o valor.' }
    : null;
}

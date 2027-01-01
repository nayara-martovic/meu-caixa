import { CurrencyPipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import {
  AbstractControl,
  NonNullableFormBuilder,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { suggestStatementMonth } from '@features/credit-cards/suggest-statement-month';
import { CreditCardApi } from '@shared/apis/credit-card-api';
import { RecurringExpenseApi } from '@shared/apis/recurring-expense-api';
import { MonthPicker } from '@shared/components/month-picker/month-picker';
import { PaymentMethod } from '@shared/enums/recurring-expense';
import { provideDatePicker } from '@shared/helpers/date-picker';
import { applyApiErrors, getValidationMessage } from '@shared/helpers/form-error';
import {
  amountValidators,
  discountValidators,
  positiveIntegerValidators,
  requiredStringValidators,
} from '@shared/helpers/form-validators';
import { parseIsoDate, parseIsoMonth, toIsoDate, toIsoMonth } from '@shared/helpers/iso-date';
import { Category } from '@shared/models/category';
import {
  CreditCard,
  CreditCardTransaction,
  CreditCardTransactionRequest,
} from '@shared/models/credit-card';

export interface CreditCardTransactionDialogData {
  creditCard: CreditCard;
  categories: Category[];
  /** Transação a editar. Sem ela, o formulário cadastra uma nova. */
  transaction?: CreditCardTransaction;
  /** Mês da fatura de uma transação nova. Sem ele, o mês é sugerido pela data da compra. */
  statementMonth?: string;
}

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

  private readonly initial = this.getInitialValues(this.transaction, this.initialMonth);
  protected readonly form = inject(NonNullableFormBuilder).group({
    description: [this.initial.description, requiredStringValidators(120)],
    categoryId: [this.initial.categoryId, Validators.required],
    date: [this.initial.date, Validators.required],
    statementMonth: [this.initial.statementMonth, Validators.required],
    originalAmount: [this.initial.originalAmount, amountValidators()],
    discount: [this.initial.discount, discountValidators()],
    recurringExpenseId: [this.initial.recurringExpenseId],
    occurrenceNumber: [
      {
        value: this.initial.occurrenceNumber,
        disabled: !this.transaction?.recurringExpenseId,
      },
      positiveIntegerValidators(),
    ],
    notes: [this.initial.notes, Validators.maxLength(500)],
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
        (expense.isActive && expense.paymentMethod === PaymentMethod.Credit) ||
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
        this.errorMessage.set(applyApiErrors(this.form, error));
      },
    });
  }

  protected getErrorMessage(control: AbstractControl): string {
    const errors = control.errors ?? {};

    if (errors['matDatepickerParse'] && control === this.form.controls.statementMonth) {
      return 'Use um mês válido, como 01/2027.';
    }

    return getValidationMessage(errors);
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

  private getInitialValues(transaction?: CreditCardTransaction, initialMonth?: string) {
    return {
      description: transaction?.description ?? '',
      categoryId: transaction?.categoryId ?? '',
      date: transaction ? parseIsoDate(transaction.date) : null,
      statementMonth: initialMonth ? parseIsoMonth(initialMonth) : null,
      originalAmount: transaction?.originalAmount ?? null,
      discount: transaction?.discount ?? null,
      recurringExpenseId: transaction?.recurringExpenseId ?? null,
      occurrenceNumber: transaction?.occurrenceNumber ?? null,
      notes: transaction?.notes ?? '',
    };
  }
}

import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { PaymentMethod } from '@shared/enums/recurring-expense';
import { CreditCard, CreditCardTransaction } from '@shared/models/credit-card';
import { RecurringExpense } from '@shared/models/recurring-expense';
import { field, fill, select, settle, submit, text } from '@shared/testing/test-utils';
import { CreditCardTransactionDialog } from './credit-card-transaction-dialog';

const CARD = { id: 2, name: 'Principal', closingDay: 2, dueDay: 9 } as CreditCard;

const EXPENSES = [
  { id: 1, description: 'Academia', paymentMethod: PaymentMethod.Credit, isActive: true },
  { id: 2, description: 'Aluguel', paymentMethod: PaymentMethod.BankTransfer, isActive: true },
  { id: 3, description: 'Curso antigo', paymentMethod: PaymentMethod.Credit, isActive: false },
] as RecurringExpense[];

const TRANSACTION: CreditCardTransaction = {
  id: 10,
  creditCardId: 2,
  categoryId: 'saude',
  description: 'Farmácia',
  date: '2026-12-02',
  originalAmount: 50,
  discount: 5,
  finalAmount: 45,
  statementMonth: '2027-01',
  recurringExpenseId: 1,
  occurrenceNumber: 4,
  notes: 'Remédio',
};

describe('CreditCardTransactionDialog', () => {
  let fixture: ComponentFixture<CreditCardTransactionDialog>;
  let http: HttpTestingController;
  const close = vi.fn();

  async function open(transaction?: CreditCardTransaction, statementMonth?: string): Promise<void> {
    close.mockClear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: MatDialogRef, useValue: { close } },
        {
          provide: MAT_DIALOG_DATA,
          useValue: {
            creditCard: CARD,
            categories: [{ id: 'saude', name: 'Saúde', notes: null }],
            transaction,
            statementMonth,
          },
        },
      ],
    });
    fixture = TestBed.createComponent(CreditCardTransactionDialog);
    http = TestBed.inject(HttpTestingController);
    fixture.detectChanges();
    http.expectOne('/api/recurring-expenses').flush(EXPENSES);
    await settle(fixture);
  }

  it('deve cadastrar uma transação e fechar a janela', async () => {
    await open();
    fill(fixture, 'description', ' Consulta ');
    await select(fixture, 'categoryId', 'Saúde');
    fill(fixture, 'date', '15/12/2026');
    fill(fixture, 'originalAmount', '120.5');
    await submit(fixture);

    const request = http.expectOne('/api/credit-cards/2/transactions');

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({
      description: 'Consulta',
      categoryId: 'saude',
      date: '2026-12-15',
      statementMonth: '2027-01',
      originalAmount: 120.5,
      discount: 0,
      recurringExpenseId: null,
      occurrenceNumber: null,
      notes: null,
    });

    request.flush(TRANSACTION);

    expect(close).toHaveBeenCalledWith(TRANSACTION);
  });

  it('deve alterar a transação sem perder os dados que não mudaram', async () => {
    await open(TRANSACTION);
    fill(fixture, 'description', 'Farmácia nova');
    await submit(fixture);

    const request = http.expectOne('/api/credit-cards/2/transactions/10');

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({
      description: 'Farmácia nova',
      categoryId: 'saude',
      date: '2026-12-02',
      statementMonth: '2027-01',
      originalAmount: 50,
      discount: 5,
      recurringExpenseId: 1,
      occurrenceNumber: 4,
      notes: 'Remédio',
    });
  });

  it('deve mostrar os campos obrigatórios sem chamar a API', async () => {
    await open();
    await submit(fixture);

    http.expectNone('/api/credit-cards/2/transactions');
    expect(text(fixture).match(/Preencha este campo\./g)).toHaveLength(5);
  });

  it('deve avisar quando a data digitada não existe', async () => {
    await open(TRANSACTION);

    expect(field(fixture, 'date').value).toBe('02/12/2026');

    fill(fixture, 'date', '31/02/2026');
    await submit(fixture);

    expect(text(fixture)).toContain('Use uma data válida, como 31/12/2026.');
    http.expectNone('/api/credit-cards/2/transactions/10');
  });

  it('deve escolher o mês da fatura no calendário sem passar pelos dias', async () => {
    await open(undefined, '2027-03');

    document.querySelectorAll<HTMLButtonElement>('mat-datepicker-toggle button')[1].click();
    await settle(fixture);
    document.querySelector<HTMLButtonElement>('[aria-label="Próximo ano"]')!.click();
    await settle(fixture);

    expect(document.querySelector('app-month-picker-header')!.textContent).toContain('2028');

    document.querySelectorAll<HTMLElement>('.mat-calendar-body-cell')[4].click();
    await settle(fixture);

    expect(field(fixture, 'statementMonth').value).toBe('05/2028');
    // O calendário sai da tela depois da animação de fechar.
    await vi.waitFor(() => expect(document.querySelector('mat-calendar')).toBeNull());
  });

  it('deve manter o mês da fatura escolhido ao trocar a data', async () => {
    await open();
    fill(fixture, 'statementMonth', '05/2027');
    fill(fixture, 'date', '15/12/2026');

    expect(field(fixture, 'statementMonth').value).toBe('05/2027');
  });

  it('deve começar na fatura recebida e mantê-la ao preencher a data', async () => {
    await open(undefined, '2027-03');

    expect(field(fixture, 'statementMonth').value).toBe('03/2027');

    fill(fixture, 'date', '15/12/2026');

    expect(field(fixture, 'statementMonth').value).toBe('03/2027');
  });

  it('deve manter o mês da fatura ao editar a data', async () => {
    await open(TRANSACTION);
    fill(fixture, 'date', '15/06/2026');

    expect(field(fixture, 'statementMonth').value).toBe('01/2027');
  });

  it('deve rejeitar desconto maior que o valor e valores com mais de 2 casas', async () => {
    await open(TRANSACTION);
    fill(fixture, 'originalAmount', '4');
    fill(fixture, 'discount', '3.999');
    await submit(fixture);

    expect(text(fixture)).toContain('Use até 2 casas decimais.');

    fill(fixture, 'discount', '5');
    await submit(fixture);

    expect(text(fixture)).toContain('O desconto não pode ser maior que o valor.');
    http.expectNone('/api/credit-cards/2/transactions/10');
  });

  it('deve listar só as despesas ativas no crédito e exigir o número da cobrança', async () => {
    await open();

    expect(field(fixture, 'occurrenceNumber').disabled).toBe(true);
    expect(await select(fixture, 'recurringExpenseId', 'Academia')).toEqual([
      'Nenhuma',
      'Academia',
    ]);
    expect(field(fixture, 'occurrenceNumber').disabled).toBe(false);

    await select(fixture, 'recurringExpenseId', 'Nenhuma');

    expect(field(fixture, 'occurrenceNumber').disabled).toBe(true);
  });

  it('deve mostrar o erro da API no campo dele', async () => {
    await open(TRANSACTION);
    await submit(fixture);
    http.expectOne('/api/credit-cards/2/transactions/10').flush(
      {
        message: 'Existem campos inválidos.',
        code: 'VALIDATION_ERROR',
        errors: [{ field: 'categoryId', message: 'Categoria não encontrada.', code: 'NOT_FOUND' }],
      },
      { status: 400, statusText: 'Bad Request' },
    );
    await settle(fixture);

    expect(text(fixture)).toContain('Categoria não encontrada.');
    expect(text(fixture)).not.toContain('Existem campos inválidos.');
    expect(close).not.toHaveBeenCalled();
  });

  it('deve mostrar o erro geral da API e permitir tentar de novo', async () => {
    await open(TRANSACTION);
    await submit(fixture);
    http
      .expectOne('/api/credit-cards/2/transactions/10')
      .flush(
        { message: 'A cobrança 4 dessa despesa já foi lançada.', code: 'ALREADY_EXISTS' },
        { status: 409, statusText: 'Conflict' },
      );
    await settle(fixture);

    expect(text(fixture)).toContain('A cobrança 4 dessa despesa já foi lançada.');

    await submit(fixture);

    http.expectOne('/api/credit-cards/2/transactions/10');
  });
});

import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { CreditCard, CreditCardTransaction } from '@shared/models/credit-card';
import { RecurringExpense } from '@shared/models/recurring-expense';
import { CreditCardTransactionDialog } from './credit-card-transaction-dialog';

const CARD = { id: 2, name: 'Principal', closingDay: 2, dueDay: 9 } as CreditCard;

const EXPENSES = [
  { id: 1, description: 'Academia', paymentMethod: 'Credit', isActive: true },
  { id: 2, description: 'Aluguel', paymentMethod: 'BankTransfer', isActive: true },
  { id: 3, description: 'Curso antigo', paymentMethod: 'Credit', isActive: false },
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
    await settle();
  }

  async function settle(): Promise<void> {
    await new Promise((resolve) => setTimeout(resolve));
    fixture.detectChanges();
  }

  function field(name: string): HTMLInputElement {
    return fixture.nativeElement.querySelector(`[formControlName="${name}"]`);
  }

  function fill(name: string, value: string): void {
    field(name).value = value;
    field(name).dispatchEvent(new Event('input'));
  }

  async function select(name: string, option: string): Promise<string[]> {
    (field(name).querySelector('.mat-mdc-select-trigger') as HTMLElement).click();
    await settle();

    const options = [...document.querySelectorAll<HTMLElement>('mat-option')];
    options.find((item) => item.textContent?.trim() === option)!.click();
    await settle();

    return options.map((item) => item.textContent!.trim());
  }

  async function submit(): Promise<void> {
    fixture.nativeElement.querySelector('button[type="submit"]').click();
    await settle();
  }

  function text(): string {
    return (fixture.nativeElement as HTMLElement).textContent!.replace(/\s+/g, ' ');
  }

  it('deve cadastrar uma transação e fechar a janela', async () => {
    await open();
    fill('description', ' Consulta ');
    await select('categoryId', 'Saúde');
    fill('date', '15/12/2026');
    fill('originalAmount', '120.5');
    await submit();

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
    fill('description', 'Farmácia nova');
    await submit();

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
    await submit();

    http.expectNone('/api/credit-cards/2/transactions');
    expect(text().match(/Preencha este campo\./g)).toHaveLength(5);
  });

  it('deve avisar quando a data digitada não existe', async () => {
    await open(TRANSACTION);

    expect(field('date').value).toBe('02/12/2026');

    fill('date', '31/02/2026');
    await submit();

    expect(text()).toContain('Use uma data válida, como 31/12/2026.');
    http.expectNone('/api/credit-cards/2/transactions/10');
  });

  it('deve escolher o mês da fatura no calendário sem passar pelos dias', async () => {
    await open(undefined, '2027-03');

    document.querySelectorAll<HTMLButtonElement>('mat-datepicker-toggle button')[1].click();
    await settle();
    document.querySelector<HTMLButtonElement>('[aria-label="Próximo ano"]')!.click();
    await settle();

    expect(document.querySelector('app-month-picker-header')!.textContent).toContain('2028');

    document.querySelectorAll<HTMLElement>('.mat-calendar-body-cell')[4].click();
    await settle();

    expect(field('statementMonth').value).toBe('05/2028');
    // O calendário sai da tela depois da animação de fechar.
    await vi.waitFor(() => expect(document.querySelector('mat-calendar')).toBeNull());
  });

  it('deve manter o mês da fatura escolhido ao trocar a data', async () => {
    await open();
    fill('statementMonth', '05/2027');
    fill('date', '15/12/2026');

    expect(field('statementMonth').value).toBe('05/2027');
  });

  it('deve começar na fatura recebida e mantê-la ao preencher a data', async () => {
    await open(undefined, '2027-03');

    expect(field('statementMonth').value).toBe('03/2027');

    fill('date', '15/12/2026');

    expect(field('statementMonth').value).toBe('03/2027');
  });

  it('deve manter o mês da fatura ao editar a data', async () => {
    await open(TRANSACTION);
    fill('date', '15/06/2026');

    expect(field('statementMonth').value).toBe('01/2027');
  });

  it('deve rejeitar desconto maior que o valor e valores com mais de 2 casas', async () => {
    await open(TRANSACTION);
    fill('originalAmount', '4');
    fill('discount', '3.999');
    await submit();

    expect(text()).toContain('Use até 2 casas decimais.');

    fill('discount', '5');
    await submit();

    expect(text()).toContain('O desconto não pode ser maior que o valor.');
    http.expectNone('/api/credit-cards/2/transactions/10');
  });

  it('deve listar só as despesas ativas no crédito e exigir o número da cobrança', async () => {
    await open();

    expect(field('occurrenceNumber').disabled).toBe(true);
    expect(await select('recurringExpenseId', 'Academia')).toEqual(['Nenhuma', 'Academia']);
    expect(field('occurrenceNumber').disabled).toBe(false);

    await select('recurringExpenseId', 'Nenhuma');

    expect(field('occurrenceNumber').disabled).toBe(true);
  });

  it('deve mostrar o erro da API no campo dele', async () => {
    await open(TRANSACTION);
    await submit();
    http.expectOne('/api/credit-cards/2/transactions/10').flush(
      {
        message: 'Existem campos inválidos.',
        code: 'VALIDATION_ERROR',
        errors: [{ field: 'categoryId', message: 'Categoria não encontrada.', code: 'NOT_FOUND' }],
      },
      { status: 400, statusText: 'Bad Request' },
    );
    await settle();

    expect(text()).toContain('Categoria não encontrada.');
    expect(text()).not.toContain('Existem campos inválidos.');
    expect(close).not.toHaveBeenCalled();
  });

  it('deve mostrar o erro geral da API e permitir tentar de novo', async () => {
    await open(TRANSACTION);
    await submit();
    http
      .expectOne('/api/credit-cards/2/transactions/10')
      .flush(
        { message: 'A cobrança 4 dessa despesa já foi lançada.', code: 'ALREADY_EXISTS' },
        { status: 409, statusText: 'Conflict' },
      );
    await settle();

    expect(text()).toContain('A cobrança 4 dessa despesa já foi lançada.');

    await submit();

    http.expectOne('/api/credit-cards/2/transactions/10');
  });
});

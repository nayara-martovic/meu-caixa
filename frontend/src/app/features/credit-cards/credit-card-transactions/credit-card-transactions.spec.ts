import { registerLocaleData } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import localePt from '@angular/common/locales/pt';
import { DEFAULT_CURRENCY_CODE, LOCALE_ID } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { CreditCardTransactions } from './credit-card-transactions';

registerLocaleData(localePt);

const CARDS = [
  { id: 1, name: 'Antigo', isActive: false },
  { id: 2, name: 'Principal', isActive: true },
];

const CATEGORIES = [{ id: 'saude', name: 'Saúde', notes: null }];

const TRANSACTIONS = [
  {
    id: 10,
    creditCardId: 2,
    categoryId: 'saude',
    description: 'Farmácia',
    date: '2026-12-02',
    originalAmount: 1250.5,
    discount: 50,
    finalAmount: 1200.5,
    statementMonth: '2027-01',
    recurringExpenseId: null,
    occurrenceNumber: null,
    notes: null,
  },
];

describe('CreditCardTransactions', () => {
  let fixture: ComponentFixture<CreditCardTransactions>;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([]),
        { provide: LOCALE_ID, useValue: 'pt-BR' },
        { provide: DEFAULT_CURRENCY_CODE, useValue: 'BRL' },
      ],
    });
    fixture = TestBed.createComponent(CreditCardTransactions);
    http = TestBed.inject(HttpTestingController);
  });

  /** Espera os resources processarem a resposta e a tela atualizar. */
  async function settle(): Promise<void> {
    await new Promise((resolve) => setTimeout(resolve));
    fixture.detectChanges();
  }

  function text(): string {
    return (fixture.nativeElement as HTMLElement).textContent!.replace(/\s+/g, ' ');
  }

  function footer(): string {
    const cells = [...(fixture.nativeElement as HTMLElement).querySelectorAll('tfoot td')];

    return cells
      .map((cell) => cell.textContent!.replace(/\s+/g, ' ').trim())
      .join(' ')
      .trim();
  }

  it('deve mostrar as transações do primeiro cartão ativo', async () => {
    fixture.detectChanges();
    http.expectOne('/api/credit-cards').flush(CARDS);
    http.expectOne('/api/categories').flush(CATEGORIES);
    await settle();
    http.expectOne('/api/credit-cards/2/transactions').flush(TRANSACTIONS);
    await settle();

    const cells = [...(fixture.nativeElement as HTMLElement).querySelectorAll('tbody td')].map(
      (cell) => cell.textContent!.replace(/\s+/g, ' ').trim(),
    );

    expect(cells).toEqual([
      '02/12/2026',
      'Farmácia',
      'Saúde',
      '01/2027',
      'R$ 1.250,50',
      'R$ 50,00',
      'R$ 1.200,50',
      'edit',
    ]);
  });

  it('deve usar o cartão da URL', async () => {
    fixture.componentRef.setInput('creditCardId', '1');
    fixture.detectChanges();
    http.expectOne('/api/credit-cards').flush(CARDS);
    http.expectOne('/api/categories').flush(CATEGORIES);
    http.expectOne('/api/credit-cards/1/transactions').flush([]);
    await settle();

    expect(text()).toContain('Nenhuma transação neste cartão.');
  });

  it('deve filtrar pelo mês da fatura da URL', async () => {
    fixture.componentRef.setInput('creditCardId', '2');
    fixture.componentRef.setInput('statementMonth', '2027-02');
    fixture.detectChanges();
    http.expectOne('/api/credit-cards').flush(CARDS);
    http.expectOne('/api/categories').flush(CATEGORIES);
    http.expectOne('/api/credit-cards/2/transactions').flush([
      ...TRANSACTIONS,
      {
        ...TRANSACTIONS[0],
        id: 11,
        description: 'Dentista',
        statementMonth: '2027-02',
        finalAmount: 0.1,
      },
    ]);
    await settle();

    expect(text()).toContain('Dentista');
    expect(text()).not.toContain('Farmácia');
    expect(footer()).toBe('Total: 1 item R$ 0,10');

    fixture.componentRef.setInput('statementMonth', undefined);
    await settle();

    expect(text()).toContain('Dentista');
    expect(text()).toContain('Farmácia');
    expect(footer()).toBe('Total: 2 itens R$ 1.200,60');
  });

  it('deve mostrar todas as faturas se o cartão não tiver transações no mês da URL', async () => {
    fixture.componentRef.setInput('creditCardId', '2');
    fixture.componentRef.setInput('statementMonth', '2030-01');
    fixture.detectChanges();
    http.expectOne('/api/credit-cards').flush(CARDS);
    http.expectOne('/api/categories').flush(CATEGORIES);
    http.expectOne('/api/credit-cards/2/transactions').flush(TRANSACTIONS);
    await settle();

    expect(text()).toContain('Farmácia');
  });

  it('deve abrir o cadastro com a fatura selecionada', async () => {
    fixture.componentRef.setInput('creditCardId', '2');
    fixture.componentRef.setInput('statementMonth', '2027-01');
    fixture.detectChanges();
    http.expectOne('/api/credit-cards').flush(CARDS);
    http.expectOne('/api/categories').flush(CATEGORIES);
    http.expectOne('/api/credit-cards/2/transactions').flush(TRANSACTIONS);
    await settle();

    const buttons = [...(fixture.nativeElement as HTMLElement).querySelectorAll('button')];
    buttons.find((button) => button.textContent?.includes('Nova transação'))!.click();
    await settle();

    const month = document.querySelector<HTMLInputElement>('[formControlName="statementMonth"]');

    expect(month?.value).toBe('01/2027');
  });

  it('deve atualizar a tabela depois de editar uma transação', async () => {
    fixture.componentRef.setInput('creditCardId', '2');
    fixture.detectChanges();
    http.expectOne('/api/credit-cards').flush(CARDS);
    http.expectOne('/api/categories').flush(CATEGORIES);
    http.expectOne('/api/credit-cards/2/transactions').flush(TRANSACTIONS);
    await settle();

    const element = fixture.nativeElement as HTMLElement;
    element.querySelector<HTMLElement>('[aria-label="Editar Farmácia"]')!.click();
    await settle();
    http.expectOne('/api/recurring-expenses').flush([]);
    await settle();
    document.querySelector<HTMLElement>('mat-dialog-container button[type="submit"]')!.click();
    http.expectOne('/api/credit-cards/2/transactions/10').flush(TRANSACTIONS[0]);

    await vi.waitFor(() => {
      fixture.detectChanges();
      http
        .expectOne('/api/credit-cards/2/transactions')
        .flush([{ ...TRANSACTIONS[0], description: 'Farmácia nova' }]);
    });
    await settle();

    expect(text()).toContain('Farmácia nova');
    expect(document.body.textContent).toContain('Transação alterada na fatura 01/2027.');
  });

  it('deve mostrar a mensagem devolvida pela API', async () => {
    fixture.componentRef.setInput('creditCardId', '99');
    fixture.detectChanges();
    http.expectOne('/api/credit-cards').flush(CARDS);
    http.expectOne('/api/categories').flush(CATEGORIES);
    http
      .expectOne('/api/credit-cards/99/transactions')
      .flush(
        { message: 'Cartão não encontrado.', code: 'NOT_FOUND' },
        { status: 404, statusText: 'Not Found' },
      );
    await settle();

    expect(text()).toContain('Cartão não encontrado.');
  });

  it('deve avisar quando a API não responde', async () => {
    fixture.detectChanges();
    http.expectOne('/api/categories').flush(CATEGORIES);
    http.expectOne('/api/credit-cards').error(new ProgressEvent('error'));
    await settle();

    expect(text()).toContain('Não foi possível acessar a API.');
  });
});

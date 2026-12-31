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

  it('should show the transactions of the first active card', async () => {
    fixture.detectChanges();
    http.expectOne('/api/credit-cards').flush(CARDS);
    http.expectOne('/api/categories').flush(CATEGORIES);
    await settle();
    http.expectOne('/api/credit-cards/2/transactions').flush(TRANSACTIONS);
    await settle();

    const cells = [...(fixture.nativeElement as HTMLElement).querySelectorAll('td')].map((cell) =>
      cell.textContent!.replace(/\s+/g, ' ').trim(),
    );

    expect(cells).toEqual([
      '02/12/2026',
      'Farmácia',
      'Saúde',
      '01/2027',
      'R$ 1.250,50',
      'R$ 50,00',
      'R$ 1.200,50',
    ]);
  });

  it('should use the card from the URL', async () => {
    fixture.componentRef.setInput('creditCardId', '1');
    fixture.detectChanges();
    http.expectOne('/api/credit-cards').flush(CARDS);
    http.expectOne('/api/categories').flush(CATEGORIES);
    http.expectOne('/api/credit-cards/1/transactions').flush([]);
    await settle();

    expect(text()).toContain('Nenhuma transação neste cartão.');
  });

  it('should filter by the statement month from the URL', async () => {
    fixture.componentRef.setInput('creditCardId', '2');
    fixture.componentRef.setInput('statementMonth', '2027-02');
    fixture.detectChanges();
    http.expectOne('/api/credit-cards').flush(CARDS);
    http.expectOne('/api/categories').flush(CATEGORIES);
    http
      .expectOne('/api/credit-cards/2/transactions')
      .flush([
        ...TRANSACTIONS,
        { ...TRANSACTIONS[0], id: 11, description: 'Dentista', statementMonth: '2027-02' },
      ]);
    await settle();

    expect(text()).toContain('Dentista');
    expect(text()).not.toContain('Farmácia');

    fixture.componentRef.setInput('statementMonth', undefined);
    await settle();

    expect(text()).toContain('Dentista');
    expect(text()).toContain('Farmácia');
  });

  it('should show all statements when the card has none in the month from the URL', async () => {
    fixture.componentRef.setInput('creditCardId', '2');
    fixture.componentRef.setInput('statementMonth', '2030-01');
    fixture.detectChanges();
    http.expectOne('/api/credit-cards').flush(CARDS);
    http.expectOne('/api/categories').flush(CATEGORIES);
    http.expectOne('/api/credit-cards/2/transactions').flush(TRANSACTIONS);
    await settle();

    expect(text()).toContain('Farmácia');
  });

  it('should show the message returned by the API', async () => {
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

  it('should explain when the API is unavailable', async () => {
    fixture.detectChanges();
    http.expectOne('/api/categories').flush(CATEGORIES);
    http.expectOne('/api/credit-cards').error(new ProgressEvent('error'));
    await settle();

    expect(text()).toContain('Não foi possível acessar a API.');
  });
});

import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Home } from './home';

describe('Home', () => {
  it('deve ter um link para a página de transações do cartão', async () => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(Home);
    await fixture.whenStable();

    const link = (fixture.nativeElement as HTMLElement).querySelector('nav a');

    expect(link?.textContent).toContain('Transações do cartão');
    expect(link?.getAttribute('href')).toBe('/credit-cards/transactions');
  });
});
